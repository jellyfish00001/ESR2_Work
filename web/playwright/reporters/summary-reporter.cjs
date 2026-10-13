/**
 * 結尾摘要：pass／fail／skip 數量、每個 skip 的原因分類與案例編號
 * 規則：@smoke 或計畫備註含 SMOKE 的案例若被 skip，整體視為失敗
 * 另輸出 CLI-test-results/summary.md
 */
const fs = require('fs');
const path = require('path');

function loadSmokeMatchers() {
  try {
    const { loadCases } = require('../scripts/lib/plan-parser.cjs');
    return loadCases()
      .filter((c) => /SMOKE/i.test(c.note))
      .flatMap((c) => [`[${c.id}]`, ...c.scripts]);
  } catch {
    return [];
  }
}

function classify(reason) {
  if (/^DATA_NOT_AVAILABLE/.test(reason)) return '缺測資';
  if (/PRECONDITION|前置/.test(reason)) return '前置失敗';
  if (/KG-\d+|known/i.test(reason)) return '已知缺口';
  return '其他';
}

class SummaryReporter {
  constructor() {
    this.results = [];
    this.smoke = loadSmokeMatchers();
  }

  printsToStdio() {
    return false;
  }

  onTestEnd(test, result) {
    const skipNote = test.annotations.find((a) => a.type === 'skip');
    const failNote = test.annotations.find((a) => a.type === 'fail');
    this.results.push({
      title: test.title,
      status: result.status,
      expectedStatus: test.expectedStatus,
      reason: (skipNote && skipNote.description) || (failNote && failNote.description) || '',
      isSmoke: test.title.includes('@smoke') || this.smoke.some((m) => test.title.includes(m)),
    });
  }

  onEnd() {
    const count = (s) => this.results.filter((r) => r.status === s).length;
    const expectedFailed = this.results.filter(
      (r) => r.status === 'failed' && r.expectedStatus === 'failed',
    );
    const unexpectedPassed = this.results.filter(
      (r) => r.status === 'passed' && r.expectedStatus === 'failed',
    );
    const skipped = this.results.filter((r) => r.status === 'skipped');
    const failed =
      count('timedOut') +
      this.results.filter((r) => r.status === 'failed' && r.expectedStatus !== 'failed').length +
      unexpectedPassed.length;
    const smokeSkipped = skipped.filter((r) => r.isSmoke);
    const lines = [
      '# 測試摘要',
      '',
      `passed ${count('passed')}｜expected-fail ${expectedFailed.length}｜failed ${failed}｜skipped ${skipped.length}｜total ${this.results.length}`,
      '',
    ];
    if (expectedFailed.length) {
      lines.push('## Expected fail 明細', '', '| 案例 | 原因 |', '|---|---|');
      for (const r of expectedFailed) {
        lines.push(`| ${r.title} | ${r.reason || 'test.fail()'} |`);
      }
      lines.push('');
    }
    if (unexpectedPassed.length) {
      lines.push('## Unexpected pass 明細', '', '| 案例 |', '|---|');
      for (const r of unexpectedPassed) {
        lines.push(`| ${r.title} |`);
      }
      lines.push('');
    }
    if (skipped.length) {
      lines.push('## Skip 明細', '', '| 分類 | smoke | 案例 | 原因 |', '|---|---|---|---|');
      for (const r of skipped) {
        lines.push(`| ${classify(r.reason)} | ${r.isSmoke ? '是' : ''} | ${r.title} | ${r.reason || '（無原因）'} |`);
      }
      lines.push('');
    }
    if (smokeSkipped.length) lines.push(`**smoke 案例被 skip：${smokeSkipped.length} 筆，視為失敗**`, '');
    if (count('passed') === 0 && skipped.length > 0) lines.push('**警告：沒有任何案例實際通過（全部被 skip）**', '');

    const text = lines.join('\n');
    console.log('\n' + text);
    try {
      const dir = path.resolve(__dirname, '../CLI-test-results');
      fs.mkdirSync(dir, { recursive: true });
      fs.writeFileSync(path.join(dir, 'summary.md'), text, 'utf8');
    } catch {
      /* 摘要檔寫入失敗不影響測試結果 */
    }
    if (smokeSkipped.length) return { status: 'failed' };
    return undefined;
  }
}

module.exports = SummaryReporter;
