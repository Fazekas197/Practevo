<script setup lang="ts">
	const planStore = usePlanStore();

	const recentSessions = [
		{
			id: 1,
			month: "OCT",
			day: 24,
			title: "Core Concepts",
			instrument: "Guitar",
			time: "45m",
		},
		{
			id: 2,
			month: "OCT",
			day: 22,
			title: "Applications",
			instrument: "Piano",
			time: "120m",
		},
		{
			id: 3,
			month: "OCT",
			day: 21,
			title: "Creativity",
			instrument: "Guitar",
			time: "30m",
		},
	];
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<PageHeader />

		<div class="flex flex-col xl:flex-row gap-3 xl:gap-12 w-full">
			<!-- Active Study Plans -->
			<div class="lg:w-fit min-w-0 space-y-3 lg:space-y-5">
				<div class="flex items-center justify-between">
					<h2>Active Study Plans</h2>
					<NuxtLink
						to="/plans"
						class="text-sm font-semibold text-text-grey hover:text-text transition-colors"
					>
						View all
					</NuxtLink>
				</div>

				<div
					class="flex overflow-x-auto snap-x snap-mandatory gap-4 pb-4 lg:gap-6 lg:min-w-md"
				>
					<PlanCard
						v-for="plan in planStore.plans
							.slice(0, 2)
							.filter((plan) => plan.status === 'active')"
						:key="plan.id"
						class="snap-start shrink-0"
						:title="plan.instrument.name"
						:dateRange="`${formatDate(plan.start_date)} - ${formatDate(plan.end_date)}`"
						:goalsCompleted="
							plan.objectives?.filter((o) => o.is_completed)
								.length
						"
						:goalsTotal="plan.objectives?.length"
						:journalsCount="0"
						:is-completed="plan.status === 'completed'"
						:completation-date="plan.completion_date"
						:to="getPlanRoute(plan.id)"
					/>
				</div>
			</div>

			<!-- Recent Sessions -->
			<div class="flex-1 w-full xl:w-fit shrink-0 space-y-3 lg:space-y-5">
				<h2>Recent Sessions</h2>

				<div class="flex flex-col gap-4">
					<SessionCard
						v-for="session in recentSessions"
						:key="session.id"
						:month="session.month"
						:day="session.day"
						:title="session.title"
						:instrument="session.instrument"
						:time="session.time"
						:to="getJournalRoute(1, session.id)"
					/>
				</div>
			</div>
		</div>
	</div>
</template>
