<script setup lang="ts">
	import { motion } from "motion-v";
	import type { JournalType } from "~/types/common";

	const plansStore = usePlanStore();
	const journalStore = useJournalStore();
	const analyticsStore = useAnalyticsStore();

	const open = ref(false);
	const route = useRoute();
	const router = useRouter();
	const planId = parseInt(route.params.id as string);
	const plan = computed(() => plansStore.getPlanById(planId));

	const types = ref(["Core Concepts", "Application", "Creativity"]);

	const visibleJournalCount = ref(4);
	const allJournals = computed(() =>
		journalStore.getJournalsByPlanId(planId),
	);
	const visibleJournals = computed(() =>
		allJournals.value.slice(0, visibleJournalCount.value),
	);

	const newGoal = ref("");

	const addGoal = async () => {
		if (newGoal.value.trim()) {
			await plansStore.addObjective(planId, newGoal.value.trim());
			newGoal.value = "";
		}
	};

	const loadingType = ref<string | null>(null);

	const addJorunal = async (type: JournalType) => {
		loadingType.value = type;
		const journal = await journalStore.addJournal({
			plan_id: planId,
			journal_type: type,
		});
		loadingType.value = null;
		if (journal) {
			router.push(getJournalRoute(planId, journal.id));
		}
	};

	// Fetch plans and journals if they aren't already in the store
	callOnce(() => plansStore.fetchPlans());
	callOnce(() => journalStore.fetchJournals());

	// Fetch analytics on initial load if plan is already completed
	callOnce(async () => {
		await plansStore.fetchPlans();
		if (plan.value?.is_completed) {
			analyticsStore.fetchPlanAnalytics(planId);
		}
	});

	const isToggling = ref(false);

	const fireConfetti = async () => {
		const confetti = (await import("canvas-confetti")).default;
		// Left side burst aimed right
		confetti({
			angle: 60,
			spread: 55,
			particleCount: 80,
			origin: { x: 0, y: 0.65 },
		});
		// Right side burst aimed left
		confetti({
			angle: 120,
			spread: 55,
			particleCount: 80,
			origin: { x: 1, y: 0.65 },
		});
	};

	const handleToggleCompletion = async () => {
		isToggling.value = true;
		if (!plan.value?.is_completed) fireConfetti();
		await plansStore.togglePlanCompletion(planId);

		// After the API call completes, fetch or clear analytics
		if (plan.value?.is_completed) {
			await analyticsStore.fetchPlanAnalytics(planId);
		} else {
			analyticsStore.clearAnalytics();
		}
		isToggling.value = false;
	};

	const isDeleting = ref(false);

	// Watch for loading finish to handle 404
	watchEffect(() => {
		if (!plansStore.loading && !plan.value && !isDeleting.value) {
			throw createError({
				statusCode: 404,
				statusMessage: "Plan not found",
				fatal: true,
			});
		}
	});

	useSeoMeta({
		title: () =>
			plan.value?.instrument?.name
				? `${plan.value.instrument.name} Plan | Practevo`
				: "Plan | Practevo",
		description: () =>
			plan.value?.instrument?.name
				? `View journals, goals, and analytics for your ${plan.value.instrument.name} study plan.`
				: "View your study plan details, journals, and practice goals.",
		robots: "noindex, nofollow",
		ogTitle: () =>
			plan.value?.instrument?.name
				? `${plan.value.instrument.name} Plan | Practevo`
				: "Plan | Practevo",
		ogDescription: () =>
			plan.value?.instrument?.name
				? `View journals, goals, and analytics for your ${plan.value.instrument.name} study plan.`
				: "View your study plan details, journals, and practice goals.",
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
		<template v-if="plansStore.loading && !plan">
			<div class="space-y-6">
				<USkeleton class="h-12 w-1/3" />
				<USkeleton class="h-6 w-1/4" />
				<div
					class="grid grid-cols-1 lg:grid-cols-2 gap-8 lg:gap-16 mt-8"
				>
					<USkeleton class="h-64 w-full" />
					<USkeleton class="h-64 w-full" />
				</div>
			</div>
		</template>
		<template v-else-if="plan">
			<!-- Header Section -->
			<div class="space-y-1 lg:space-y-3">
				<h1>{{ plan?.instrument?.name }} Plan</h1>
				<div class="flex items-center gap-2 lg:gap-3 flex-wrap">
					<Label v-if="plan.is_completed" type="Completed" />
					<Label
						v-for="label in plan?.study_areas"
						:key="label.name"
						:type="label.name"
					/>
				</div>
				<p class="text-text-grey">
					{{ plan?.start_date ? formatDate(plan.start_date) : "" }} -
					{{ plan?.end_date ? formatDate(plan.end_date) : "" }}
				</p>
			</div>

			<!-- Toggle Completion Button -->
			<UButton
				icon="i-lucide:check"
				:label="
					plan?.is_completed
						? 'Mark as in progress'
						: 'Mark as completed'
				"
				class="w-fit px-4"
				:loading="isToggling"
				:disabled="isToggling"
				@click="handleToggleCompletion"
			/>

			<!-- Analytics Section (above journals when completed) -->
			<div
				v-if="plan.is_completed || analyticsStore.loading"
				class="space-y-4 lg:space-y-6"
			>
				<h2>Practice Analytics</h2>
				<PlanAnalyticsSection
					:analytics="analyticsStore.analytics"
					:loading="
						analyticsStore.loading ||
						isToggling ||
						(plan.is_completed &&
							!analyticsStore.analytics &&
							!analyticsStore.error)
					"
				/>
			</div>

			<!-- Main Content -->
			<div class="grid grid-cols-1 lg:grid-cols-2 gap-8 lg:gap-16">
				<!-- Journals Column -->
				<div class="space-y-2 lg:space-y-6">
					<div class="flex items-center justify-between gap-5">
						<h2>Your Journals</h2>
						<UPopover
							v-if="!plan.is_completed"
							:ui="{ content: 'ring-0' }"
						>
							<UButton
								icon="i-lucide-plus"
								label="New Entry"
								class="w-fit rounded-xl px-8! py-2! font-semibold"
							/>

							<template #content>
								<div class="flex flex-col gap-2">
									<UButton
										v-for="type in types"
										:key="type"
										:label="type"
										class="w-full px-8! py-2! font-semibold"
										:loading="loadingType === type"
										:disabled="loadingType !== null"
										@click="addJorunal(type as JournalType)"
									/>
								</div>
							</template>
						</UPopover>
					</div>

					<div class="flex flex-col gap-4">
						<EmptyPlaceholder
							v-if="allJournals.length === 0"
							message="No sessions yet."
							link-text="Use the New Entry button above to log your first session."
							class="w-full cursor-default!"
						/>
						<motion.div
							v-for="(journal, index) in visibleJournals"
							:key="journal.id"
							:initial="{ opacity: 0, y: 15 }"
							:animate="{ opacity: 1, y: 0 }"
							:transition="{ duration: 0.3, delay: index * 0.05 }"
						>
							<SessionCard
								:created_at="journal.created_at"
								:title="journal.journal_type"
								:instrument="journal.instrument_name"
								:total_time="journal.total_time"
								:to="
									getJournalRoute(
										$route.params.id as string,
										journal.id,
									)
								"
								class="w-full max-w-none lg:max-w-none"
							/>
						</motion.div>
						<UButton
							v-if="visibleJournalCount < allJournals.length"
							label="Show more"
							variant="ghost"
							color="neutral"
							icon="i-lucide-chevron-down"
							class="w-full"
							@click="visibleJournalCount += 4"
						/>
					</div>
				</div>

				<!-- Goals Column -->
				<div class="space-y-2 lg:space-y-6">
					<h2>Your Goals</h2>

					<div class="space-y-2 lg:space-y-3 pt-1 w-fit">
						<motion.div
							v-for="(goal, index) in plan?.objectives"
							:key="goal.id || index"
							class="flex items-center justify-between w-full gap-2"
							:initial="{ opacity: 0, x: -10 }"
							:animate="{ opacity: 1, x: 0 }"
							:transition="{
								duration: 0.25,
								delay: index * 0.04,
							}"
						>
							<UCheckbox
								:model-value="goal.is_completed"
								@update:model-value="
									plansStore.toggleObjectiveCompletion(
										planId,
										goal.id,
									)
								"
								:disabled="plan.is_completed"
								:label="goal.objective"
							/>
							<UButton
								v-if="!plan.is_completed"
								icon="i-lucide-x"
								color="neutral"
								variant="ghost"
								class="text-text-grey hover:text-error hover:bg-error/10 size-9 place-self-start"
								@click="
									plansStore.removeObjective(planId, goal.id)
								"
							/>
						</motion.div>

						<div
							v-if="!plan.is_completed"
							class="flex items-center gap-3 mt-4 opacity-50 focus-within:opacity-100 transition-opacity"
						>
							<UCheckbox disabled />
							<input
								type="text"
								v-model="newGoal"
								@keydown.enter="addGoal"
								placeholder="Add new goal..."
								class="bg-transparent border-none outline-none focus:outline-none focus:ring-0 text-text font-semibold w-full placeholder:text-text-grey"
							/>
						</div>
					</div>
				</div>
			</div>

			<!-- Buttons -->
			<div class="space-x-4 space-y-2 md:space-y-0 md:flex">
				<UButton
					v-if="!plan.is_completed"
					color="primary"
					class="lg:w-fit px-15"
					icon="i-lucide:pen-line"
					:to="`/plans/${planId}/edit`"
					>Edit</UButton
				>
				<UModal
					v-model:open="open"
					close-icon="i-lucide-x"
					title="Delete plan"
				>
					<UButton
						color="error"
						class="lg:w-fit px-15"
						icon="i-lucide:trash-2"
						>Delete</UButton
					>
					<template #body>
						<div class="text-center">
							<h2>Are you sure you want to delete this plan?</h2>
							<h3 class="text-text-grey">
								This action can't be undone.
							</h3>
						</div>
						<div class="flex items-center gap-4 mt-8">
							<UButton label="Cancel" @click="open = false" />
							<UButton
								label="Delete"
								color="error"
								:loading="plansStore.loading"
								@click="
									async () => {
										isDeleting = true;
										await plansStore.deletePlan(planId);
										navigateTo('/plans');
									}
								"
							/>
						</div>
					</template>
				</UModal>
			</div>
		</template>
	</motion.div>
</template>
