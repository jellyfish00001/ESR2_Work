import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class LocalDateTimeService {
  getUTCOffset(): string {
    const currentDate = new Date(); // 取得當前日期時間
    const offset = -currentDate.getTimezoneOffset() / 60; // 計算偏移量（將分鐘轉換成小時）
    const sign = offset >= 0 ? '+' : '-'; // 判斷正負號
    const hours = Math.floor(Math.abs(offset)); // 絕對值的小時部分
    const minutes = Math.abs(currentDate.getTimezoneOffset() % 60); // 絕對值的分鐘部分

    return `UTC${sign}${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}`; // 格式化為 UTC 偏移
  }

  convertToUserTimeZone(date: Date): string {
    const localOffsetInMinutes = new Date().getTimezoneOffset(); // 获取本地偏移(分钟)
    console.log('localOffsetInMinutes:', localOffsetInMinutes);
    const localTime = new Date(date.getTime() - localOffsetInMinutes * 60 * 1000); // 转换时间戳到本地
    console.log('localTime:', localTime);
    return localTime.toISOString(); // 返回 ISO 格式的字符串
  }

  convertToUserTimeZoneString(date: Date): string {
    const localOffsetInMinutes = new Date().getTimezoneOffset(); // 获取本地偏移(分钟)
    console.log('localOffsetInMinutes:', localOffsetInMinutes);

    // 通过时区偏移量转换成本地时间
    const localTime = new Date(date.getTime() - localOffsetInMinutes * 60 * 1000); // 调整到本地时间
    console.log('localTime:', localTime);

    // 将 Date 转换成格式化字符串 "YYYY/MM/DD HH:mm"
    const year = localTime.getFullYear(); // 获取年份
    const month = String(localTime.getMonth() + 1).padStart(2, '0'); // 获取月份并补全为两位数
    const day = String(localTime.getDate()).padStart(2, '0'); // 获取日期并补全为两位数
    const hours = String(localTime.getHours()).padStart(2, '0'); // 获取小时并补全为两位数
    const minutes = String(localTime.getMinutes()).padStart(2, '0'); // 获取分钟并补全为两位数

    // 返回目标格式的日期时间字符串
    return `${year}/${month}/${day}`;
}

}
