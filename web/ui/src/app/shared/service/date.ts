/**
 * 轉爲後端需要的年份
 * @param date 年份
 * @returns 例如：2023
 */
export function dateToYear(date: Date) {
  const year = date.getFullYear();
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
 * 日光節約時間判斷
 * 取得「現在」與「目標日期」的偏移差（分鐘）
 * 正值表示目標日期比現在更接近 UTC（常見於目標日期落在 DST）
 */
export function getDstDeltaMinutes(dateValue: any): number {
  const d = dateValue instanceof Date ? dateValue : new Date(dateValue);
  if (isNaN(d.getTime())) return 0;
  return new Date().getTimezoneOffset() - d.getTimezoneOffset();
}

/**
 * 將本地時間轉換為北京時間（UTC+8）傳送給後端
 * 邏輯說明：後端默認接取UTC時間，所以需要轉換為北京時間
 */
export function convertToAsiaTime(dateValue: any, isFromUTC8: boolean = true, returnDefault: boolean = true): Date {

  // 如果 returnDefault 為 false 且 dateValue 為空，直接回傳 dateValue
  if (!dateValue && !returnDefault) {
    return dateValue;
  }

  // 如果 returnDefault 為 true 且 dateValue 為空，回傳當前日期
  if (!dateValue && returnDefault) {
    return new Date();
  }

  let date: Date;

  // 處理不同的輸入格式
  if (dateValue instanceof Date) {
    date = dateValue;
  } else if (typeof dateValue === 'string') {
    date = new Date(dateValue);
  } else {
    date = new Date();
  }

  // 檢查日期是否有效
  if (isNaN(date.getTime())) {
    return new Date();
  }

  // 獲取本地時區偏移量（分鐘）
  const localOffsetInMinutes = new Date().getTimezoneOffset();
  // 獲取本地時區偏移量（小時）
  const localOffsetInHours = localOffsetInMinutes / 60;

  // 計算日光節約時差
  const dstOffsetInHours = -(getDstDeltaMinutes(date) / 60);
  // 北京時間是 UTC+8
  const beijingOffsetInHours = 8;
  // 計算需要調整的小時數+8
  const adjustmentHours = beijingOffsetInHours;

  // 創建調整後的北京時間
  const beijingTime = new Date(date.getTime() + (adjustmentHours - dstOffsetInHours) * 60 * 60 * 1000);

  // 如果不是UTC8要加上偏差的小時數
  if (!isFromUTC8) {
    return new Date(beijingTime.getTime() + (localOffsetInHours + dstOffsetInHours) * 60 * 60 * 1000);
  }

  return beijingTime;
}

/**
 * 格式化純日期欄位（如 cash_detail.rdate）。
 * 字串若已是 yyyy/MM/dd 或 yyyy-MM-dd 則直接標準化；其餘沿用 Date 解析（同原 formatDate）。
 */
export function formatDateOnly(value: string | Date | null | undefined): string | null {
  if (value == null || value === '') {
    return null;
  }

  if (typeof value === 'string') {
    const trimmed = value.trim();
    if (/^\d{4}[/-]\d{2}[/-]\d{2}/.test(trimmed)) {
      return trimmed.substring(0, 10).replace(/-/g, '/');
    }
  }

  const date = value instanceof Date ? value : new Date(value);
  if (isNaN(date.getTime())) {
    return null;
  }

  return dateToString2(date);
}

/**
 * 格式化日期時間欄位（如 Uber rdate）。
 * 字串優先擷取日期與時間部分；其餘沿用 Date 解析。
 */
export function formatDateTimeOnly(value: string | Date | null | undefined): string | null {
  if (value == null || value === '') {
    return null;
  }

  if (typeof value === 'string') {
    const trimmed = value.trim().replace('T', ' ');
    if (/^\d{4}[/-]\d{2}[/-]\d{2}/.test(trimmed)) {
      const datePart = trimmed.substring(0, 10).replace(/-/g, '/');
      const timeRaw = trimmed.substring(11).trim();
      if (!timeRaw) {
        return `${datePart} 00:00:00`;
      }
      const parts = timeRaw.split(':');
      const hours = (parts[0] ?? '00').padStart(2, '0');
      const minutes = (parts[1] ?? '00').padStart(2, '0');
      const seconds = (parts[2] ?? '00').padStart(2, '0');
      return `${datePart} ${hours}:${minutes}:${seconds}`;
    }
  }

  const date = value instanceof Date ? value : new Date(value);
  if (isNaN(date.getTime())) {
    return null;
  }

  const datePart = dateToString2(date);
  const hours = String(date.getHours()).padStart(2, '0');
  const minutes = String(date.getMinutes()).padStart(2, '0');
  const seconds = String(date.getSeconds()).padStart(2, '0');
  return `${datePart} ${hours}:${minutes}:${seconds}`;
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
export function numberToChinese(num: number) {
  const chineseNumbers = ['零', '一', '二', '三', '四', '五', '六', '七', '八', '九'];
  return num.toString().split('').map(digit => chineseNumbers[parseInt(digit)]).join('');
}


/**
 * 取小數點兩位數
 */
export function formatNumber(value: any, options: { isInteger?: boolean } = {}): string {
  if (value === null || value === undefined) return ''; // 判断值是否为空，返回空字符串
  const numericValue = parseFloat(value);               // 将输入的值转换成浮点数
  const formatterOptions = options.isInteger
    ? {}                                                // 如果是整数模式，不应用小数位格式化选项
    : {
        minimumFractionDigits: numericValue % 1 !== 0 ? 2 : 0, // 如果有小数部分，显示两位小数；否则显示整数
        maximumFractionDigits: 2                              // 最多保留两位小数
      };
  return new Intl.NumberFormat('en-US', formatterOptions).format(
    options.isInteger ? Math.round(numericValue) : numericValue // 根据条件是否将值取整
  );
}

/**
 * 取整數 (四舍五入)
 */
export function formatNumberRoundedInteger(value: any): string {
  if (value === null || value === undefined) return ''; // 判断值是否为空，返回空字符串
  const numericValue = parseFloat(value);               // 将输入的值转换成浮点数
  const roundedValue = Math.round(numericValue);        // 如果有浮点数，取整（四舍五入）

  return new Intl.NumberFormat('en-US', {}).format(roundedValue); // 格式化为整数并返回
}
