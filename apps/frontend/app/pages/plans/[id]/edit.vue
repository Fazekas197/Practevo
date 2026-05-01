<script setup lang="ts">
	import type { CreatePlanPayload } from "~/types/plans";
	import type { PlanFormState } from "~/components/Form/Plan.vue";

	const route = useRoute();
	const router = useRouter();
	const planStore = usePlanStore();

	const planId = Number(route.params.id);
	const plan = planStore.getPlanById(planId);

	const onSubmit = async (state: PlanFormState) => {
		if (!plan || !state.instrument) return;

		const payload: CreatePlanPayload = {
			start_date: state.startDate?.toString() || "",
			end_date: state.endDate?.toString() || "",
			objectives: state.objectives.map((o) => o.objective),
			instrument_id: state.instrument.id,
			study_area_ids: state.categories.map((c) => c.id),
		};

		await planStore.updatePlan(planId, payload);
		router.push(`/plans/${planId}`);
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			:title="`Edit Plan: ${plan?.instrument.name}`"
			description="Something wrong? Modify the plan."
		/>

		<FormPlan :plan="plan" @submit="onSubmit" :loading="planStore.loading" />
	</div>
</template>
