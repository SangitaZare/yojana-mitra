import { LanguageCode } from '../../core/i18n/language.service';
import { DocumentType } from './documents.models';

/** Document type names and tips come from the database in all three languages. */
export function documentTypeName(type: DocumentType | undefined, language: LanguageCode): string {
  if (!type) {
    return '';
  }
  return language === 'mr' ? type.nameMr : language === 'hi' ? type.nameHi : type.nameEn;
}

export function documentTypeHowToGet(type: DocumentType, language: LanguageCode): string {
  return language === 'mr' ? type.howToGetMr : language === 'hi' ? type.howToGetHi : type.howToGetEn;
}
