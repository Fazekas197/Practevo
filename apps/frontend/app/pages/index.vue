<script setup lang="ts">
	import { motion } from "motion-v";
	const planStore = usePlanStore();
	const journalStore = useJournalStore();

	const userStore = useUserStore();
	const greeting = `Welcome, ${userStore.user?.first_name}!`;

	callOnce(() => planStore.fetchPlans());
	callOnce(() => journalStore.fetchJournals());

	useSeoMeta({
		title: "Dashboard | Practevo",
		description:
			"View your active study plans, recent practice sessions, and track your musical progress.",
		robots: "noindex, nofollow",
		ogTitle: "Dashboard | Practevo",
		ogDescription:
			"View your active study plans, recent practice sessions, and track your musical progress.",
		ogType: "website",
		ogSiteName: "Practevo",
		twitterCard: "summary",
	});
</script>

<template>
	<motion.div
		class="space-y-7 lg:space-y-10"
		:initial="{ opacity: 0, y: 20 }"
		:animate="{ opacity: 1, y: 0 }"
		:transition="{ duration: 0.4 }"
	>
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
					<div
						v-if="planStore.loading"
						class="w-80 h-48 rounded-2xl bg-bg-secondary p-6 space-y-4 shrink-0"
					>
						<USkeleton class="h-6 w-1/3" />
						<USkeleton class="h-8 w-2/3" />
						<USkeleton class="h-4 w-full" />
						<USkeleton class="h-4 w-full mt-auto" />
					</div>
					<template v-else>
						<EmptyPlaceholder
							v-if="
								planStore.plans.filter(
									(plan) => !plan.is_completed,
								).length === 0
							"
							message="There are no plans."
							link-text="Click here to create one"
							to="/plans/add"
							class="snap-start shrink-0"
						/>
						<motion.div
							v-for="(plan, index) in planStore.plans
								.filter((plan) => !plan.is_completed)
								.slice(0, 2)"
							:key="plan.id"
							:initial="{ opacity: 0, y: 15 }"
							:animate="{ opacity: 1, y: 0 }"
							:transition="{ duration: 0.3, delay: index * 0.05 }"
							class="snap-start shrink-0"
						>
							<PlanCard
								class="snap-start shrink-0"
								:title="plan.instrument.name"
								:dateRange="`${formatDate(plan.start_date)} - ${formatDate(plan.end_date)}`"
								:goalsCompleted="
									plan.objectives?.filter(
										(o) => o.is_completed,
									).length
								"
								:goalsTotal="plan.objectives?.length"
								:journalsCount="
									journalStore.getJournalsByPlanId(plan.id)
										.length
								"
								:is-completed="plan.is_completed"
								:completation-date="plan.finish_date"
								:to="getPlanRoute(plan.id)"
							/>
						</motion.div>
					</template>
				</div>
			</div>

			<!-- Recent Sessions -->
			<div
				v-if="journalStore.journals.length > 0"
				class="flex-1 w-full xl:w-fit shrink-0 space-y-3 lg:space-y-5"
			>
				<h2>Recent Sessions</h2>

				<div class="flex flex-col gap-4">
					<div
						v-if="journalStore.loading"
						class="w-full md:w-96 rounded-2xl bg-bg-secondary p-6 space-y-4 shrink-0"
					>
						<USkeleton class="h-4 w-full" />
						<USkeleton class="h-8 w-2/3" />
					</div>
					<motion.div
						v-for="(journal, index) in journalStore.journals.slice(
							0,
							3,
						)"
						:key="index"
						:initial="{ opacity: 0, y: 15 }"
						:animate="{ opacity: 1, y: 0 }"
						:transition="{ duration: 0.3, delay: index * 0.05 }"
					>
						<SessionCard
							:created_at="journal.created_at"
							:title="journal.journal_type"
							:instrument="journal.instrument_name"
							:total_time="journal.total_time"
							:to="getJournalRoute(journal.plan_id, journal.id)"
						/>
					</motion.div>
				</div>
			</div>
		</div>
	</motion.div>
</template>
