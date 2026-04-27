<script setup lang="ts">
	import type { Instrument, StudyArea } from "~/types/common";
	import type { Plan } from "~/types/plans";
	import type { PlanFormState } from "~/components/Form/Plan.vue";

	const planStore = usePlanStore();
	const router = useRouter();

	const onSubmit = (state: PlanFormState) => {
		const planData: Omit<Plan, "id" | "created_at"> = {
			start_date: state.startDate?.toString() || "",
			end_date: state.endDate?.toString() || "",
			is_completed: false,
			objectives: state.objectives.map((o, idx) => ({
				...o,
				id: idx + 1,
				created_at: new Date().toISOString(),
			})),
			instrument: state.instrument as Instrument,
			study_areas: state.categories as StudyArea[],
		};

		planStore.addPlan(planData);
		router.push("/plans");
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10 max-w-3xl">
		<PageHeader
			title="Add Study Plan"
			description="Define a new study plan for your Digital Studio library. Focus on clarity and flow."
		/>

		<FormPlan @submit="onSubmit" />
	</div>
</template>
