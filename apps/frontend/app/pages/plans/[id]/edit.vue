<script setup lang="ts">
	import { motion } from "motion-v";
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

	useSeoMeta({
		title: () =>
			plan?.instrument?.name
				? `Edit ${plan.instrument.name} Plan | Practevo`
				: "Edit Plan | Practevo",
		description: () =>
			plan?.instrument?.name
				? `Modify the schedule, goals, and details of your ${plan.instrument.name} study plan.`
				: "Edit your study plan details and practice goals.",
		robots: "noindex, nofollow",
		ogTitle: () =>
			plan?.instrument?.name
				? `Edit ${plan.instrument.name} Plan | Practevo`
				: "Edit Plan | Practevo",
		ogDescription: () =>
			plan?.instrument?.name
				? `Modify the schedule, goals, and details of your ${plan.instrument.name} study plan.`
				: "Edit your study plan details and practice goals.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<motion.div
		class="space-y-7 lg:space-y-10 max-w-3xl"
		:initial="{ opacity: 0, y: 20 }"
		:animate="{ opacity: 1, y: 0 }"
		:transition="{ duration: 0.4 }"
	>
		<PageHeader
			:title="`Edit Plan: ${plan?.instrument.name}`"
			description="Something wrong? Modify the plan."
		/>

		<FormPlan
			:plan="plan"
			@submit="onSubmit"
			:loading="planStore.loading"
		/>
	</motion.div>
</template>
