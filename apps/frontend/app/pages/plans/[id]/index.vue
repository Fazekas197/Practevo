<script setup lang="ts">
	const plansStore = usePlanStore();
	const route = useRoute();
	const planId = parseInt(route.params.id as string);
	const plan = plansStore.getPlanById(planId);

	const journals = [
		{
			month: "OCT",
			day: 24,
			title: "Core Concepts",
			instrument: "Guitar",
			time: "45m",
		},
		{
			month: "OCT",
			day: 22,
			title: "Applications",
			instrument: "Piano",
			time: "120m",
		},
		{
			month: "OCT",
			day: 21,
			title: "Creativity",
			instrument: "Guitar",
			time: "30m",
		},
	];

	const newGoal = ref("");

	const addGoal = () => {
		if (newGoal.value.trim()) {
			plansStore.addObjective(planId, newGoal.value.trim());
			newGoal.value = "";
		}
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<!-- Header Section -->
		<div class="space-y-1 lg:space-y-3">
			<h1>{{ plan?.instrument?.name }} Plan</h1>
			<div class="flex items-center gap-2 lg:gap-3 flex-wrap">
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

		<!-- Main Content -->
		<div class="grid grid-cols-1 lg:grid-cols-2 gap-8 lg:gap-16">
			<!-- Journals Column -->
			<div class="space-y-2 lg:space-y-6">
				<div class="flex items-center justify-between gap-5">
					<h2>Your Journals</h2>
					<UButton
						icon="i-lucide-plus"
						label="New Entry"
						class="w-fit rounded-xl px-8! py-2! font-semibold"
					/>
				</div>

				<div class="flex flex-col gap-4">
					<SessionCard
						v-for="(journal, index) in journals"
						:key="index"
						:month="journal.month"
						:day="journal.day"
						:title="journal.title"
						:instrument="journal.instrument"
						:time="journal.time"
						:to="getJournalRoute($route.params.id as string, index)"
						class="w-full max-w-none lg:max-w-none"
					/>
				</div>
			</div>

			<!-- Goals Column -->
			<div class="space-y-2 lg:space-y-6">
				<h2>Your Goals</h2>

				<div class="space-y-2 lg:space-y-3 pt-1">
					<div
						v-for="(goal, index) in plan?.objectives"
						:key="index"
						class="flex items-center gap-3"
					>
						<UCheckbox
							v-model="goal.is_completed"
							:label="goal.content"
						/>
					</div>

					<div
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
	</div>
</template>
