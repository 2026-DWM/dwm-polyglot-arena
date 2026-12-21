export type PlacementQuestion = {
  id: string;
  unitNumber: number;
  prompt: string;
  auxiliaryReading?: string | null;
  options: string[];
};

export type PlacementStart = {
  attemptId: string;
  courseId: string;
  languageCode: string;
  courseTitle: string;
  direction: string;
  questions: PlacementQuestion[];
};

export type PlacementAnswer = {
  questionId: string;
  selectedOptionIndex: number;
};

export type PlacementUnitBreakdown = {
  unitNumber: number;
  unitTitle: string;
  correctCount: number;
  totalCount: number;
};

export type PlacementResult = {
  attemptId: string;
  scorePercent: number;
  correctCount: number;
  totalQuestions: number;
  recommendedUnitNumber: number;
  recommendedUnitTitle: string;
  recommendedLevel: string;
  appliedToCourse: boolean;
  awardedXp: number;
  breakdown: PlacementUnitBreakdown[];
};