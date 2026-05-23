import type { PlanAnalytics } from "~/types/analytics";

export const useAnalyticsStore = defineStore("analytics", () => {
	const analytics = ref<PlanAnalytics | null>(null);
	const loading = ref(false);
	const error = ref<string | null>(null);

	const { apiFetch } = useApiFetch();

	const fetchPlanAnalytics = async (planId: number) => {
		loading.value = true;
		error.value = null;
		try {
			analytics.value = await apiFetch<PlanAnalytics>(
				`/analytics/plans/${planId}`,
			);
		} catch (e: any) {
			error.value = e.message || "Failed to fetch analytics";
			console.error("fetchPlanAnalytics error:", e);
			analytics.value = null;
		} finally {
			loading.value = false;
		}
	};

	const clearAnalytics = () => {
		analytics.value = null;
		error.value = null;
	};

	return {
		analytics,
		loading,
		error,
		fetchPlanAnalytics,
		clearAnalytics,
	};
});
