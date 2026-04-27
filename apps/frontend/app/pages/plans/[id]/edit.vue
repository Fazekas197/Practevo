<script setup lang="ts">
	import type { Plan } from "~/types/plans";
	import type { PlanFormState } from "~/components/Form/Plan.vue";

	const route = useRoute();
	const router = useRouter();
	const planStore = usePlanStore();

	const planId = Number(route.params.id);
	const plan = planStore.getPlanById(planId);

	const onSubmit = (state: PlanFormState) => {
		if (!plan) return;

		const planData: Omit<Plan, "id" | "created_at"> = {
			start_date: state.startDate?.toString() || "",
			end_date: state.endDate?.toString() || "",
			is_completed: plan.is_completed,
			objectives: state.objectives.map((o, idx) => ({
				...o,
				id: idx + 1,
				created_at: new Date().toISOString(),
			})),
			instrument: state.instrument!,
			study_areas: state.categories,
		};

		planStore.updatePlan(planId, planData);
		router.push(`/plans/${planId}`);
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			:title="`Edit Plan: ${plan?.instrument.name}`"
			description="Something wrong? Modify the plan."
		/>

		<FormPlan :plan="plan" @submit="onSubmit" />
	</div>
</template>
