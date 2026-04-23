<script setup lang="ts">
	const planStore = usePlanStore();
	const journalStore = useJournalStore();

	const activePlans = computed(() =>
		planStore.plans.filter((plan) => plan.status === "active"),
	);
	const completedPlans = computed(() =>
		planStore.plans.filter((plan) => plan.status === "completed"),
	);
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<PageHeader
			title="Study Plans"
			description="Manage your musical evolution and practice sessions."
		/>
		<UButton
			icon="i-lucide-plus"
			label="Add Plan"
			class="w-fit rounded-xl px-8! py-2! font-semibold"
			to="/plans/add"
		/>

		<div class="space-y-5 lg:space-y-6">
			<div
				class="flex items-center lg:gap-x-10 justify-between lg:justify-start"
			>
				<h2>Active Study Plans</h2>
				<Label :type="`${activePlans.length} CURRENT`" />
			</div>
			<div
				class="flex overflow-x-auto snap-x snap-mandatory gap-4 pb-4 lg:gap-6"
			>
				<PlanCard
					v-for="plan in activePlans"
					:key="plan.id"
					class="snap-start shrink-0"
					:title="plan.instrument.name"
					:dateRange="`${formatDate(plan.start_date)} - ${formatDate(plan.end_date)}`"
					:goalsCompleted="
						plan.objectives?.filter((o) => o.is_completed).length
					"
					:goalsTotal="plan.objectives?.length"
					:journalsCount="
						journalStore.getJournalsByPlanId(plan.id).length
					"
					:is-completed="plan.status === 'completed'"
					:completation-date="plan.completion_date"
					:to="getPlanRoute(plan.id)"
				/>
			</div>
		</div>

		<div class="space-y-5 lg:space-y-6">
			<div
				class="flex items-center lg:gap-x-10 justify-between lg:justify-start"
			>
				<h2>Finished Plans</h2>
				<Label :type="`${completedPlans.length} COMPLETED`" />
			</div>
			<div
				class="flex overflow-x-auto snap-x snap-mandatory gap-4 pb-4 lg:gap-6"
			>
				<PlanCard
					v-for="plan in completedPlans"
					:key="plan.id"
					class="snap-start shrink-0"
					icon="i-lucide:music-2"
					:title="plan.instrument.name"
					:dateRange="`${formatDate(plan.start_date)} - ${formatDate(plan.end_date)}`"
					:goalsCompleted="
						plan.objectives?.filter((o) => o.is_completed).length
					"
					:goalsTotal="plan.objectives?.length"
					:journalsCount="0"
					:is-completed="plan.status === 'completed'"
					:completation-date="plan.completion_date"
					:to="getPlanRoute(plan.id)"
				/>
			</div>
		</div>
	</div>
</template>
