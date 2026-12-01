import { credits, xp, type DailyGoal, type UserSummary } from "@/lib/api/types";

export const userMock: UserSummary = {
  name: "Marta",
  streakDays: 12,
  credits: credits(1240),
};

export const dailyGoalMock: DailyGoal = {
  current: xp(30),
  target: xp(50),
};
