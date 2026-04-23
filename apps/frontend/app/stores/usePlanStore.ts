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

	const getPlanById = (id: number) => {
		return plans.value.find((p) => p.id === id);
	};

	return {
		plans,
		addPlan,
		getPlanById,
	};
});
