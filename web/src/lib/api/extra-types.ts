export type QuizItem = {
  cardId: string;
  prompt: string;
  auxiliaryReading?: string | null;
  options: string[];
  correctOptionIndex: number;
};

export type QuizActivity = {
  lessonId: string;
  languageCode: string;
  direction: string;
  items: QuizItem[];
};

export type ClozeItem = {
  cardId: string;
  maskedSentence: string;
  missingWord: string;
  translation: string;
  auxiliaryReading?: string | null;
  options: string[];
};

export type ClozeActivity = {
  lessonId: string;
  languageCode: string;
  direction: string;
  items: ClozeItem[];
};

export type DictationItem = {
  cardId: string;
  targetText: string;
  translation: string;
  auxiliaryReading?: string | null;
  speechLangTag?: string | null;
  options: string[];
};

export type DictationActivity = {
  lessonId: string;
  languageCode: string;
  direction: string;
  items: DictationItem[];
};

export type TrueFalseItem = {
  cardId: string;
  prompt: string;
  auxiliaryReading?: string | null;
  shownTranslation: string;
  isTrue: boolean;
  correctTranslation: string;
};

export type TrueFalseActivity = {
  lessonId: string;
  languageCode: string;
  direction: string;
  items: TrueFalseItem[];
};

export type MemoryTile = {
  tileId: string;
  pairId: string;
  text: string;
  auxiliaryReading?: string | null;
  side: string;
};

export type MemoryActivity = {
  lessonId: string;
  languageCode: string;
  direction: string;
  tiles: MemoryTile[];
};

export type AnagramItem = {
  cardId: string;
  meaning: string;
  auxiliaryReading?: string | null;
  targetWord: string;
  scrambledChars: string[];
};

export type AnagramActivity = {
  lessonId: string;
  languageCode: string;
  direction: string;
  items: AnagramItem[];
};