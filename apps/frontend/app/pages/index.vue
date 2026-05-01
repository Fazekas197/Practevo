<script setup lang="ts">
	const planStore = usePlanStore();
	const journalStore = useJournalStore();

	const userStore = useUserStore();
	const greeting = `Welcome, ${userStore.user?.first_name}!`;

	callOnce(() => planStore.fetchPlans());
	callOnce(() => journalStore.fetchJournals());
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<PageHeader :title="greeting" />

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
							.filter((plan) => !plan.is_completed)"
						:key="plan.id"
						class="snap-start shrink-0"
						:title="plan.instrument.name"
						:dateRange="`${formatDate(plan.start_date)} - ${formatDate(plan.end_date)}`"
						:goalsCompleted="
							plan.objectives?.filter((o) => o.is_completed)
								.length
						"
						:goalsTotal="plan.objectives?.length"
						:journalsCount="
							journalStore.getJournalsByPlanId(plan.id).length
						"
						:is-completed="plan.is_completed"
						:completation-date="plan.finish_date"
						:to="getPlanRoute(plan.id)"
					/>
				</div>
			</div>

			<!-- Recent Sessions -->
			<div class="flex-1 w-full xl:w-fit shrink-0 space-y-3 lg:space-y-5">
				<h2>Recent Sessions</h2>

				<div class="flex flex-col gap-4">
					<SessionCard
						v-for="(journal, index) in journalStore.journals.slice(
							0,
							3,
						)"
						:key="index"
						:created_at="journal.created_at"
						:title="journal.journal_type"
						:instrument="journal.instrument_name"
						:total_time="journal.total_time"
						:to="getJournalRoute(journal.plan_id, journal.id)"
					/>
				</div>
			</div>
		</div>
	</div>
</template>
