export interface PlanAnalytics {
	plan_id: number;
	total_practice_time: number;
	session_count: number;
	average_session_duration: number;
	objectives_completed: number;
	objectives_total: number;
	time_by_study_area: Record<string, number>;
	time_by_journal_type: Record<string, number>;
	sessions_by_week: Record<string, number>;
}
