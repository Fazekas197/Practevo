import type { BaseEntity, StudyArea } from "./common";

export interface Exercise extends BaseEntity {
	name: string;
	description: string;
	steps: ExerciseStep[];
	exercise_tips: ExerciseTip[];
	study_area: StudyArea | null;
}

// Matches backend ExerciseTipResponseDto exactly
export interface ExerciseTip {
	order_nr: number;
	content: string;
}

export interface ExerciseStep {
	content: string;
	order_number: number;
	sub_steps?: SubStep[];
}

export interface SubStep {
	content: string;
	order_number: number;
}

export interface CreateExercisePayload {
	name: string;
	studyAreaId: number;
	description?: string;
	steps: ExerciseStep[];
	tips: string[];
}
