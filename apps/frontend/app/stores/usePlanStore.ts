import type { Plan } from "~/types/plans";

export const usePlanStore = defineStore("plan", () => {
	const plans = ref<Plan[]>([]);

	const addPlan = (plan: Omit<Plan, "id" | "created_at">) => {
		const newPlan: Plan = {
			...plan,
			id: plans.value.length + 1,
			created_at: formatDate(new Date()),
		};
		plans.value.push(newPlan);
		return newPlan;
	};

	const updatePlan = (
		id: number,
		data: Omit<Plan, "id" | "created_at">,
	) => {
		const index = plans.value.findIndex((p) => p.id === id);
		const existing = plans.value[index];
		if (!existing) return;

		plans.value[index] = {
			...existing,
			...data,
			id: existing.id,
			created_at: existing.created_at,
		};

		return plans.value[index];
	};

	const deletePlan = (id: number) => {
		const journalStore = useJournalStore();
		plans.value = plans.value.filter((p) => p.id !== id);
		journalStore.deletePlanJournals(id);
	};

	const addObjective = (id: number, content: string) => {
		const plan = getPlanById(id);
		if (plan) {
			if (!plan.objectives) plan.objectives = [];
			const maxId = plan.objectives.reduce(
				(max, obj) => Math.max(max, obj.id),
				0,
			);
			plan.objectives.push({
				id: maxId + 1,
				content,
				is_completed: false,
				created_at: formatDate(new Date()),
			});
		}
	};

	const removeObjective = (planId: number, objectiveId: number) => {
		const plan = getPlanById(planId);
		if (plan && plan.objectives) {
			plan.objectives = plan.objectives.filter(
				(obj) => obj.id !== objectiveId,
			);
		}
	};

	const getPlanById = (id: number) => {
		return plans.value.find((p) => p.id === id);
	};

	return {
		plans,
		addPlan,
		updatePlan,
		getPlanById,
		addObjective,
		removeObjective,
		deletePlan,
	};
});
