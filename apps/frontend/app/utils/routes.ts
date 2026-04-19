export const getPlanRoute = (planId: string | number) => `/plans/${planId}`;
export const getJournalRoute = (planId: string | number, journalId: string | number) => `/plans/${planId}/journals/${journalId}`;
export const getExerciseRoute = (exerciseId: string | number) => `/exercises/${exerciseId}`;
