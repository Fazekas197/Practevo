import type { BaseEntity, StudyArea } from "./common";

export interface Exercise extends BaseEntity {
	name: string;
	description: string;
	ai_generated: boolean;
	tips?: ExerciseTip[];
	steps: ExerciseStep[];
	study_area: StudyArea;
}

export interface ExerciseTip extends BaseEntity {
	content: string;
	order_number: number;
	exercise_id: number;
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
