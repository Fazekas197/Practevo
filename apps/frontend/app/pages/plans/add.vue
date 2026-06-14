<script setup lang="ts">
	import { motion } from "motion-v";
	import type { CreatePlanPayload } from "~/types/plans";
	import type { PlanFormState } from "~/components/Form/Plan.vue";

	const planStore = usePlanStore();
	const router = useRouter();

	const onSubmit = async (state: PlanFormState) => {
		if (!state.instrument) return;

		const payload: CreatePlanPayload = {
			start_date: state.startDate?.toString() || "",
			end_date: state.endDate?.toString() || "",
			objectives: state.objectives.map((o) => o.objective),
			instrument_id: state.instrument.id,
			study_area_ids: state.categories.map((c) => c.id),
		};

		await planStore.addPlan(payload);
		router.push("/plans");
	};

	useSeoMeta({
		title: 'Create Study Plan | Practevo',
		description: 'Set up a new music study plan with goals, instruments, and a practice schedule.',
		robots: 'noindex, nofollow',
		ogTitle: 'Create Study Plan | Practevo',
		ogDescription: 'Set up a new music study plan with goals, instruments, and a practice schedule.',
		ogType: 'website',
		ogSiteName: 'Practevo',
		twitterCard: 'summary',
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
			title="Add Study Plan"
			description="Define a new study plan for your Digital Studio library. Focus on clarity and flow."
		/>

		<FormPlan @submit="onSubmit" :loading="planStore.loading" />
	</motion.div>
</template>
