<script setup lang="ts">
	import { motion } from "motion-v";

	const planStore = usePlanStore();
	const journalStore = useJournalStore();

	const activePlans = computed(() =>
		planStore.plans.filter((plan) => !plan.is_completed),
	);
	const completedPlans = computed(() =>
		planStore.plans.filter((plan) => plan.is_completed),
	);
	callOnce(() => planStore.fetchPlans());
	callOnce(() => journalStore.fetchJournals());

	useSeoMeta({
		title: 'Study Plans | Practevo',
		description: 'Browse and manage all your active and completed music study plans in one place.',
		robots: 'noindex, nofollow',
		ogTitle: 'Study Plans | Practevo',
		ogDescription: 'Browse and manage all your active and completed music study plans in one place.',
		ogType: 'website',
		ogSiteName: 'Practevo',
		twitterCard: 'summary',
	});
</script>

<template>
	<motion.div
		class="space-y-7 lg:space-y-10"
		:initial="{ opacity: 0, y: 20 }"
		:animate="{ opacity: 1, y: 0 }"
		:transition="{ duration: 0.4 }"
	>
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

		<div v-if="planStore.loading" class="space-y-5 lg:space-y-6">
			<USkeleton class="h-8 w-48 mb-4" />
			<div class="flex overflow-x-auto gap-4 lg:gap-6 pb-4">
				<div
					v-for="i in 2"
					:key="i"
					class="w-80 h-48 rounded-2xl bg-bg-secondary p-6 space-y-4 shrink-0"
				>
					<USkeleton class="h-6 w-1/3" />
					<USkeleton class="h-8 w-2/3" />
					<USkeleton class="h-4 w-full" />
					<USkeleton class="h-4 w-full mt-auto" />
				</div>
			</div>
		</div>

		<template v-else>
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
					<EmptyPlaceholder
						v-if="activePlans.length === 0"
						message="There are no plans."
						link-text="Click here to create one"
						to="/plans/add"
						class="snap-start shrink-0"
					/>
					<motion.div
						v-for="(plan, index) in activePlans"
						:key="plan.id"
						class="snap-start shrink-0"
						:initial="{ opacity: 0, y: 15 }"
						:animate="{ opacity: 1, y: 0 }"
						:transition="{ duration: 0.3, delay: index * 0.05 }"
					>
						<PlanCard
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
					</motion.div>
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
					<EmptyPlaceholder
						v-if="completedPlans.length === 0"
						message="No completed plans yet."
						link-text="Completed plans will appear here."
						:to="
							activePlans.length > 0
								? getPlanRoute(activePlans[0]!.id)
								: '/plans/add'
						"
						class="snap-start shrink-0"
					/>
					<motion.div
						v-for="(plan, index) in completedPlans"
						:key="plan.id"
						class="snap-start shrink-0"
						:initial="{ opacity: 0, y: 15 }"
						:animate="{ opacity: 1, y: 0 }"
						:transition="{ duration: 0.3, delay: index * 0.05 }"
					>
						<PlanCard
							icon="i-lucide:music-2"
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
					</motion.div>
				</div>
			</div>
		</template>
	</motion.div>
</template>
