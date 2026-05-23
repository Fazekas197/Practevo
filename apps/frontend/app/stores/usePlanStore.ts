import type { Plan, CreatePlanPayload, PlanObjective } from "~/types/plans";

export const usePlanStore = defineStore("plan", () => {
	const plans = ref<Plan[]>([]);
	const loading = ref(false);
	const error = ref<string | null>(null);

	const { apiFetch } = useApiFetch();
	const metadataStore = useMetadataStore();
	const journalStore = useJournalStore(); // Keeping this as it's used in deletePlan

	const fetchPlans = async () => {
		loading.value = true;
		error.value = null;
		try {
			plans.value = await apiFetch<Plan[]>("/plan");
		} catch (e: any) {
			error.value = e.message || "Failed to fetch plans";
			console.error("fetchPlans error:", e);
		} finally {
			loading.value = false;
		}
	};

	const addPlan = async (payload: CreatePlanPayload) => {
		loading.value = true;
		error.value = null;
		try {
			const savedPlan = await apiFetch<Plan>("/plan", {
				method: "POST",
				body: payload,
			});

			plans.value.unshift(savedPlan);
		} catch (e: any) {
			error.value = e.message || "Failed to create plan";
			console.error("addPlan error:", e);
		} finally {
			loading.value = false;
		}
	};

	const updatePlan = async (id: number, payload: CreatePlanPayload) => {
		loading.value = true;
		error.value = null;
		try {
			const updatedPlan = await apiFetch<Plan>(`/plan/${id}`, {
				method: "PUT",
				body: payload,
			});

			const index = plans.value.findIndex((p) => p.id === id);
			if (index !== -1) {
				plans.value[index] = updatedPlan;
			}
		} catch (e: any) {
			error.value = e.message || "Failed to update plan";
			console.error("updatePlan error:", e);
		} finally {
			loading.value = false;
		}
	};

	const deletePlan = async (id: number) => {
		loading.value = true;
		error.value = null;
		try {
			await apiFetch(`/plan/${id}`, { method: "DELETE" });
			plans.value = plans.value.filter((p) => p.id !== id);
			journalStore.deletePlanJournals(id);
		} catch (e: any) {
			error.value = e.message || "Failed to delete plan";
			console.error("deletePlan error:", e);
		} finally {
			loading.value = false;
		}
	};

	const addObjective = async (planId: number, objectiveText: string) => {
		loading.value = true;
		error.value = null;
		try {
			const newObjectives = await apiFetch<PlanObjective[]>(
				`/plan/${planId}/objectives`,
				{
					method: "POST",
					body: [objectiveText],
				},
			);

			const plan = getPlanById(planId);
			if (plan) {
				if (!plan.objectives) plan.objectives = [];
				plan.objectives.push(...newObjectives);
			}
		} catch (e: any) {
			error.value = e.message || "Failed to add objective";
			console.error("addObjective error:", e);
		} finally {
			loading.value = false;
		}
	};

	const removeObjective = async (planId: number, objectiveId: number) => {
		error.value = null;

		const plan = getPlanById(planId);
		let previousObjectives: PlanObjective[] | undefined;

		// Optimistic Update
		if (plan && plan.objectives) {
			previousObjectives = [...plan.objectives];
			plan.objectives = plan.objectives.filter(
				(obj) => obj.id !== objectiveId,
			);
		}

		try {
			await apiFetch(`/plan/${planId}/${objectiveId}`, {
				method: "DELETE",
			});
		} catch (e: any) {
			// Rollback on failure
			if (plan && previousObjectives) {
				plan.objectives = previousObjectives;
			}
			error.value = e.message || "Failed to delete objective";
			console.error("removeObjective error:", e);
		}
	};

	const togglePlanCompletion = async (planId: number) => {
		error.value = null;

		const plan = getPlanById(planId);
		let previousIsCompleted: boolean | undefined;
		let previousFinishDate: string | undefined;

		// Optimistic Update
		if (plan) {
			previousIsCompleted = plan.is_completed;
			previousFinishDate = plan.finish_date;
			plan.is_completed = !plan.is_completed;
			plan.finish_date = plan.is_completed
				? new Date().toISOString()
				: undefined;
		}

		try {
			await apiFetch(`/plan/${planId}/complete`, {
				method: "PUT",
			});
		} catch (e: any) {
			// Rollback on failure
			if (plan && previousIsCompleted !== undefined) {
				plan.is_completed = previousIsCompleted;
				plan.finish_date = previousFinishDate;
			}
			error.value = e.message || "Failed to toggle plan completion";
			console.error("togglePlanCompletion error:", e);
		}
	};

	const toggleObjectiveCompletion = async (
		planId: number,
		objectiveId: number,
	) => {
		error.value = null;

		const plan = getPlanById(planId);
		let objective: PlanObjective | undefined;

		// Optimistic Update
		if (plan && plan.objectives) {
			objective = plan.objectives.find((o) => o.id === objectiveId);
			if (objective) {
				objective.is_completed = !objective.is_completed;
			}
		}

		try {
			await apiFetch(
				`/plan/${planId}/objective/${objectiveId}/complete`,
				{
					method: "PUT",
				},
			);
		} catch (e: any) {
			// Rollback on failure
			if (objective) {
				objective.is_completed = !objective.is_completed;
			}
			error.value = e.message || "Failed to toggle objective completion";
			console.error("toggleObjectiveCompletion error:", e);
		}
	};

	const getPlanById = (id: number) => {
		return plans.value.find((p) => p.id === id);
	};

	return {
		plans,
		loading,
		error,
		fetchPlans,
		addPlan,
		updatePlan,
		deletePlan,
		getPlanById,
		addObjective,
		removeObjective,
		togglePlanCompletion,
		toggleObjectiveCompletion,
	};
});
