import type { BaseEntity, StudyArea, Instrument, PlanStatus } from "./common";

export interface Plan extends BaseEntity {
	name: string;
	description: string;
	start_date: string;
	end_date: string;
	completion_date?: string;
	study_area: StudyArea;
	instrument: Instrument;
	status: PlanStatus;
	objectives?: PlanObjective[];
}

export interface PlanObjective extends BaseEntity {
	content: string;
	is_completed: boolean;
}
