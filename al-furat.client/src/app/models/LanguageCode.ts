export enum LanguageCode {
  Ar = 'Ar',
  En = 'En'
}
export function parseLanguageCode(input: string | null | undefined | LanguageCode): LanguageCode | undefined {
  if (!input) return undefined;

  switch (input.toLowerCase()) {
    case 'ar':
      return LanguageCode.Ar;
    case 'en':
      return LanguageCode.En;
    default:
      return undefined;
  }
}
