<script setup lang="ts">
	const studyPlans = [
		{
			id: 1,
			icon: "i-lucide-music",
			title: "Guitar Plan",
			dateRange: "12.03.2026 - 12.07.2026",
			goalsCompleted: 0,
			goalsTotal: 10,
			journalsCount: 10,
			isCompleted: false,
		},
		{
			id: 2,
			icon: "i-lucide-piano",
			title: "Piano Plan",
			dateRange: "12.03.2026 - 12.07.2026",
			goalsCompleted: 4,
			goalsTotal: 12,
			journalsCount: 24,
			isCompleted: false,
		},
		{
			id: 3,
			icon: "i-lucide-piano",
			title: "Piano Plan",
			dateRange: "12.03.2026 - 12.07.2026",
			goalsCompleted: 12,
			goalsTotal: 12,
			journalsCount: 24,
			isCompleted: true,
			completationDate: "12.07.2026",
		},
	];

	const activePlans = computed(() =>
		studyPlans.filter((plan) => !plan.isCompleted),
	);
	const completedPlans = computed(() =>
		studyPlans.filter((plan) => plan.isCompleted),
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
					:icon="plan.icon"
					:title="plan.title"
					:dateRange="plan.dateRange"
					:goalsCompleted="plan.goalsCompleted"
					:goalsTotal="plan.goalsTotal"
					:journalsCount="plan.journalsCount"
					:is-completed="plan.isCompleted"
					:completation-date="plan.completationDate"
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
					:icon="plan.icon"
					:title="plan.title"
					:dateRange="plan.dateRange"
					:goalsCompleted="plan.goalsCompleted"
					:goalsTotal="plan.goalsTotal"
					:journalsCount="plan.journalsCount"
					:is-completed="plan.isCompleted"
					:completation-date="plan.completationDate"
					:to="getPlanRoute(plan.id)"
				/>
			</div>
		</div>
	</div>
</template>
