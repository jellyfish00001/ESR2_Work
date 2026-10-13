/**
 * 轉爲後端需要的年份
 * @param date 年份
 * @returns 例如：2023
 */
export function dateToYear(date: Date) {
  const year = date.getFullYear();
  // const month = date.getMonth() + 1;
  // const monthStr = month < 10 ? '0' + month : month;
  // const day = date.getDate();
  // const dayStr = day < 10 ? '0' + day : day;
  return year;
}

/**
 * 轉爲後端需要的年月份
 * @param date 年月份
 * @returns 例如：2023-01
 */
export function dateToYearMonth(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  return year + '-' + monthStr;
}


/**
 * 轉爲後端需要的日期
 * @param date 日期
 * @returns 例如：2023-04-13
 */
export function dateToString(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  const day = date.getDate();
  const dayStr = day < 10 ? '0' + day : day;
  return year + '-' + monthStr + '-' + dayStr;
}


/**
 * 轉爲後端需要的日期
 * @param date 日期
 * @returns 例如：2023/04/13
 */
export function dateToString2(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  const day = date.getDate();
  const dayStr = day < 10 ? '0' + day : day;
  return year + '/' + monthStr + '/' + dayStr;
}


/**
 * 轉爲後端需要的時間
 * @param date 時間
 * @returns 例如：13:33
 */
export function dateToTimeFormat(date: Date) {
  const hour = date.getHours();
  const hourStr = hour < 10 ? '0' + hour : hour;
  const minute = date.getMinutes();
  const minuteStr = minute < 10 ? '0' + minute : minute;
  return `${hourStr}:${minuteStr}`;
}

/**
 * 轉爲table呈現的時間格式
 * @param date 時間
 * @returns 例如：2023-04-13 13:33(四)
 */
export function dateToTableFormat(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  const day = date.getDate();
  const dayStr = day < 10 ? '0' + day : day;
  const hour = date.getHours();
  const hourStr = hour < 10 ? '0' + hour : hour;
  const minute = date.getMinutes();
  const minuteStr = minute < 10 ? '0' + minute : minute;
  const dayOfWeek = date.getDay();
  let upperNumberOfDayOfWeek = '';
  switch (dayOfWeek) {
    case 0:
      upperNumberOfDayOfWeek = '日';
      break;
    case 1:
      upperNumberOfDayOfWeek = '一';
      break;
    case 2:
      upperNumberOfDayOfWeek = '二';
      break;
    case 3:
      upperNumberOfDayOfWeek = '三';
      break;
    case 4:
      upperNumberOfDayOfWeek = '四';
      break;
    case 5:
      upperNumberOfDayOfWeek = '五';
      break;
    case 6:
      upperNumberOfDayOfWeek = '六';
      break;
  }
  return `${year}-${monthStr}-${dayStr} ${hourStr}:${minuteStr}(${upperNumberOfDayOfWeek})`;
}
/**
 * 轉爲Csv呈現的時間格式
 * @param date 時間
 * @returns 例如：2023-04-13(四)
 */
export function dateToCsvFormat(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  const day = date.getDate();
  const dayStr = day < 10 ? '0' + day : day;
  const dayOfWeek = date.getDay();
  let upperNumberOfDayOfWeek = '';
  switch (dayOfWeek) {
    case 0:
      upperNumberOfDayOfWeek = '日';
      break;
    case 1:
      upperNumberOfDayOfWeek = '一';
      break;
    case 2:
      upperNumberOfDayOfWeek = '二';
      break;
    case 3:
      upperNumberOfDayOfWeek = '三';
      break;
    case 4:
      upperNumberOfDayOfWeek = '四';
      break;
    case 5:
      upperNumberOfDayOfWeek = '五';
      break;
    case 6:
      upperNumberOfDayOfWeek = '六';
      break;
  }
  return `${year}-${monthStr}-${dayStr}(${upperNumberOfDayOfWeek})`;
}

/**
 * 轉爲編輯呈現的時間格式
 * @param date 時間
 * @returns 例如：2023-04-13 13:33
 */
export function dateToEditFormat(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  const day = date.getDate();
  const dayStr = day < 10 ? '0' + day : day;
  const hour = date.getHours();
  const hourStr = hour < 10 ? '0' + hour : hour;
  const minute = date.getMinutes();
  const minuteStr = minute < 10 ? '0' + minute : minute;
  return `${year}-${monthStr}-${dayStr} ${hourStr}:${minuteStr}`;
}

/**
 * 轉爲編輯呈現的時間格式
 * @param date 時間
 * @returns 例如：2023/04/13 13:33
 */
export function dateToEditFormat2(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  const day = date.getDate();
  const dayStr = day < 10 ? '0' + day : day;
  const hour = date.getHours();
  const hourStr = hour < 10 ? '0' + hour : hour;
  const minute = date.getMinutes();
  const minuteStr = minute < 10 ? '0' + minute : minute;
  return `${year}/${monthStr}/${dayStr} ${hourStr}:${minuteStr}`;
}

/**
 * 轉爲給後端保存的時間格式
 * @param date 時間
 * @returns 例如：2023-04-13 13:33:30
 */
export function dateToSaveFormat(date: Date) {
  const year = date.getFullYear();
  const month = date.getMonth() + 1;
  const monthStr = month < 10 ? '0' + month : month;
  const day = date.getDate();
  const dayStr = day < 10 ? '0' + day : day;
  const hour = date.getHours();
  const hourStr = hour < 10 ? '0' + hour : hour;
  const minute = date.getMinutes();
  const minuteStr = minute < 10 ? '0' + minute : minute;
  const second = date.getSeconds();
  const secondStr = second < 10 ? '0' + second : second;
  return `${year}-${monthStr}-${dayStr} ${hourStr}:${minuteStr}:${secondStr}`;
}

/**
 * 轉爲excel編輯呈現的時間格式
 * @param date 時間
 * @returns 例如：13:33:30
 */
export function dateToExcelFormat(date: Date) {
  const hour = date.getHours();
  const hourStr = hour < 10 ? '0' + hour : hour;
  const minute = date.getMinutes();
  const minuteStr = minute < 10 ? '0' + minute : minute;
  const second = date.getSeconds();
  const secondStr = second < 10 ? '0' + second : second;
  return `${hourStr}:${minuteStr}:${secondStr}`;
}

/**
 * 後端傳回的零時區轉爲前端呈現的+8時區
 * @param date 時間
 * @returns 例如：2023-06-08 01:00(四) ————> 2023-06-08 09:00(四)
 */
export function returnDateToChinaTime(date: Date) {
  return dateToTableFormat(new Date(date.getTime() + 8 * 60 * 60 * 1000));
}

/**
 * 後端傳回的零時區轉爲呈現的+8時區
 * @param date 時間
 * @returns 例如：2023-06-08 01:00(四) ————> 2023-06-08 09:00(四)
 */
export function returnShippingDateToChinaTime(date: Date) {
  return dateToEditFormat(new Date(date.getTime() + 8 * 60 * 60 * 1000));
}

/**
 * 24小時制轉為12小時制 AM/PM
 * @param time 時間
 * @returns 例如：13:00 ————> 1:00 PM
 */
export function hourConversion(time: string) {
  const date = new Date(`2023-06-06 ${time}`);
  const formattedTime = date.toLocaleString('en-US', {
    hour: 'numeric',
    minute: 'numeric',
    hour12: false,
  });
  return formattedTime;
}

// 数字转中文数字的函数
export function numberToChinese(num:number) {
  const chineseNumbers = ['零', '一', '二', '三', '四', '五', '六', '七', '八', '九'];
  return num.toString().split('').map(digit => chineseNumbers[parseInt(digit)]).join('');
}