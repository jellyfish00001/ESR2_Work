import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';

const require = createRequire(import.meta.url);
const { ROOT, loadCases } = require('./lib/plan-parser.cjs');
const repoRoot = path.resolve(ROOT, '..');
const taskRoot = path.join(repoRoot, '.cursor', 'tasks');
const planRoot = path.join(ROOT, 'plans');
const indexPath = path.join(taskRoot, '01-線上繳款-索引.md');
const strict = process.argv.includes('--strict');
const summaryOnly = process.argv.includes('--summary');
const normalize = (value) =>
    String(value || '')
        .toLocaleLowerCase()
        .replace(/[`*_~]/g, '')
        .replace(/[^\p{L}\p{N}]+/gu, '');

function decodeLinkPath(value) {
    try {
        return decodeURIComponent(value);
    } catch {
        return value;
    }
}

function loadTaskFiles() {
    const indexText = fs.readFileSync(indexPath, 'utf8');
    const taskLinks = new Map();
    for (const line of indexText.split(/\r?\n/)) {
        if (!/^\|\s*\d+\s*\|/.test(line)) continue;
        const match = line.match(/\[([^\]]+)\]\(\.\/([^)#]+\.md)(?:#[^)]*)?\)/);
        if (!match) continue;
        const target = decodeLinkPath(match[2]);
        const fullPath = path.join(taskRoot, target);
        if (fs.existsSync(fullPath)) {
            taskLinks.set(fullPath, match[1]);
        }
    }
    return [...taskLinks].map(([fullPath, indexLabel]) => ({ fullPath, indexLabel }));
}

function extractSections(task) {
    const text = fs.readFileSync(task.fullPath, 'utf8').replace(/^\uFEFF/, '');
    const lines = text.split(/\r?\n/);
    const sections = [];
    let inFence = false;
    let sourceSpecEnded = false;
    let title = task.indexLabel;

    for (const line of lines) {
        if (line.trim().startsWith('```')) {
            inFence = !inFence;
            continue;
        }
        if (inFence) continue;
        const heading = line.match(/^(#{1,6})\s+(.+?)\s*#*\s*$/);
        if (!heading) continue;

        const level = heading[1].length;
        const headingText = heading[2].trim();
        if (level === 1 && title === task.indexLabel) {
            title = headingText;
            continue;
        }
        if (level === 2 && /^(實作釐清|Plan 執行狀態|Plan 初版|Plan)$/i.test(headingText)) {
            sourceSpecEnded = true;
        }
        if (!sourceSpecEnded && level >= 2) {
            sections.push({ title: headingText, level });
        }
    }

    return { ...task, title, sections };
}

function parseReferences(cases) {
    return cases.flatMap((testCase) =>
        String(testCase.spec || '')
            .split(/<br\s*\/?\s*>/i)
            .map((entry) => entry.trim().replace(/^`+|`+$/g, '').trim())
            .filter(Boolean)
            .map((reference) => ({ reference, testCase })),
    );
}

function referenceMatchesTask(reference, task) {
    const documentPart = reference.split(/[#＃]/, 1)[0].trim();
    const normalizedDocument = normalize(documentPart.replace(/^.*[/\\]/, '').replace(/\.md$/i, ''));
    const normalizedTitle = normalize(task.title);
    const normalizedStem = normalize(path.basename(task.fullPath, '.md'));
    return (
        normalizedDocument === normalizedTitle ||
        normalizedDocument === normalizedStem ||
        normalizedDocument.includes(normalizedTitle) ||
        normalizedTitle.includes(normalizedDocument)
    );
}

function referenceMatchesSection(reference, section) {
    const anchor = reference.split(/[#＃]/).slice(1).join('#').trim();
    if (!anchor) return false;
    const normalizedAnchor = normalize(anchor);
    const normalizedHeading = normalize(section.title);
    if (!normalizedAnchor || !normalizedHeading) return false;
    if (normalizedAnchor === normalizedHeading) return true;
    const shorterLength = Math.min(normalizedAnchor.length, normalizedHeading.length);
    const longerLength = Math.max(normalizedAnchor.length, normalizedHeading.length);
    if (shorterLength < 3 || shorterLength / longerLength < 0.5) return false;
    return normalizedAnchor.includes(normalizedHeading) || normalizedHeading.includes(normalizedAnchor);
}

function loadScopeNotes() {
    const notes = [];
    const visit = (dir) => {
        for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
            const fullPath = path.join(dir, entry.name);
            if (entry.isDirectory()) {
                if (!entry.name.startsWith('_legacy')) visit(fullPath);
            } else if (entry.name.endsWith('.md') && !['README.md', 'INDEX.md', 'TEST-MATRIX.md', '_TEMPLATE.md'].includes(entry.name)) {
                const content = fs.readFileSync(fullPath, 'utf8');
                for (const line of content.split(/\r?\n/)) {
                    if (/不在範圍|不需測試|純說明|外部系統/.test(line)) {
                        notes.push({ file: fullPath, line, normalized: normalize(line) });
                    }
                }
            }
        }
    };
    visit(planRoot);
    return notes;
}

function hasScopeNote(task, section, scopeNotes) {
    const taskNames = [normalize(task.title), normalize(path.basename(task.fullPath, '.md'))]
        .filter((value) => value.length >= 3);
    const headingName = normalize(section.title);
    if (headingName.length < 2) return false;
    return scopeNotes.some((note) => {
        const namesTask = taskNames.some((name) => note.normalized.includes(name));
        return namesTask && note.normalized.includes(headingName);
    });
}

const cases = loadCases();
const references = parseReferences(cases);
const tasks = loadTaskFiles().map(extractSections);
const scopeNotes = loadScopeNotes();
const results = [];

for (const task of tasks) {
    for (const section of task.sections) {
        const matchingReferences = references.filter(
            ({ reference }) => referenceMatchesTask(reference, task) && referenceMatchesSection(reference, section),
        );
        let status = 'uncovered';
        if (matchingReferences.length) status = 'covered';
        else if (hasScopeNote(task, section, scopeNotes)) status = 'out-of-scope';
        results.push({
            task: path.basename(task.fullPath),
            section: section.title,
            status,
            cases: matchingReferences.map(({ testCase }) => testCase.id),
        });
    }
}

const count = (status) => results.filter((item) => item.status === status).length;
const summary = {
    taskFiles: tasks.length,
    specificationSections: results.length,
    covered: count('covered'),
    outOfScope: count('out-of-scope'),
    uncovered: count('uncovered'),
};
if (summaryOnly) {
    console.log(JSON.stringify({
        summary,
        byTask: tasks.map((task) => {
            const taskResults = results.filter((item) => item.task === path.basename(task.fullPath));
            return {
                task: path.basename(task.fullPath),
                covered: taskResults.filter((item) => item.status === 'covered').length,
                outOfScope: taskResults.filter((item) => item.status === 'out-of-scope').length,
                uncovered: taskResults.filter((item) => item.status === 'uncovered').map((item) => item.section),
            };
        }),
    }, null, 2));
} else {
    console.log(JSON.stringify({ summary, gaps: results.filter((item) => item.status !== 'covered') }, null, 2));
}
if (strict && summary.uncovered > 0) process.exit(1);
