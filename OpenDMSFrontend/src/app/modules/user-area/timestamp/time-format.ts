/** The formats in which a timestamp can be shown. The names are the ones of the enum "TimeFormat" of the backend. */
export type TimeFormat = 'Iso8601' | 'American' | 'European';

/** All formats, in the order in which they are offered to the user. */
export const timeFormats: TimeFormat[] = ['Iso8601', 'American', 'European'];

/** The format which is used when no format was chosen, for example because nobody is logged in. */
export const defaultTimeFormat: TimeFormat = 'Iso8601';

/** Returns the given format if it is a known one and null otherwise, which states that no format was chosen. */
export function toChosenTimeFormat(timeFormat: string | null | undefined): TimeFormat | null {
  return timeFormats.find(knownTimeFormat => knownTimeFormat === timeFormat) ?? null;
}

/** Returns the given format if it is a known one and the default-format otherwise. */
export function toTimeFormat(timeFormat: string | null | undefined): TimeFormat {
  return toChosenTimeFormat(timeFormat) ?? defaultTimeFormat;
}

/**
 * Formats a point in time in the given format.
 *
 * The point in time is shown in the time-zone of the device, and every format ends with the offset of that
 * time-zone to UTC, so that the shown time is unambiguous:
 * - Iso8601: "2026-12-07 14:05:09 +01:00"
 * - American: "12/07/2026 02:05 PM +01:00"
 * - European: "07.12.2026 14:05 +01:00"
 */
export function formatTimestamp(timestamp: Date, timeFormat: TimeFormat): string {
  const year: string = String(timestamp.getFullYear()).padStart(4, '0');
  const month: string = twoDigits(timestamp.getMonth() + 1);
  const day: string = twoDigits(timestamp.getDate());
  const hours: number = timestamp.getHours();
  const minutes: string = twoDigits(timestamp.getMinutes());
  const offset: string = formatOffset(timestamp);
  switch (timeFormat) {
    case 'Iso8601': {
      return `${year}-${month}-${day} ${twoDigits(hours)}:${minutes}:${twoDigits(timestamp.getSeconds())} ${offset}`;
    }
    case 'American': {
      //the 12-hour-clock has no hour 0: midnight and noon are both shown as 12.
      const hoursOfHalfDay: number = hours % 12 === 0 ? 12 : hours % 12;
      const halfDay: string = hours < 12 ? 'AM' : 'PM';
      return `${month}/${day}/${year} ${twoDigits(hoursOfHalfDay)}:${minutes} ${halfDay} ${offset}`;
    }
    case 'European': {
      return `${day}.${month}.${year} ${twoDigits(hours)}:${minutes} ${offset}`;
    }
  }
}

function formatOffset(timestamp: Date): string {
  //"getTimezoneOffset" counts the minutes from the local time to UTC, so its sign is the opposite of the offset which is shown.
  const offsetInMinutes: number = -timestamp.getTimezoneOffset();
  const sign: string = offsetInMinutes < 0 ? '-' : '+';
  const absoluteOffsetInMinutes: number = Math.abs(offsetInMinutes);
  return `${sign}${twoDigits(Math.floor(absoluteOffsetInMinutes / 60))}:${twoDigits(absoluteOffsetInMinutes % 60)}`;
}

function twoDigits(value: number): string {
  return String(value).padStart(2, '0');
}
