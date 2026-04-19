<script setup lang="ts">
	const plan = {
		title: "Guitar Plan",
		labels: ["TECHNIQUE", "CREATIVITY", "RHYTHM"],
		dateRange: "01.01.2026 - 01.03.2026",
	};

	const journals = [
		{
			month: "OCT",
			day: 24,
			title: "Core Concepts",
			instrument: "Guitar",
			time: "45m",
			link: "/",
		},
		{
			month: "OCT",
			day: 22,
			title: "Applications",
			instrument: "Piano",
			time: "120m",
			link: "/",
		},
		{
			month: "OCT",
			day: 21,
			title: "Creativity",
			instrument: "Guitar",
			time: "30m",
			link: "/",
		},
	];

	const goals = ref([
		{ label: "Improve Rhythm", done: true },
		{ label: "Learn Major Scale", done: false },
		{ label: "Learn Minor Scale", done: false },
		{ label: "Learn Pentatonic Scale", done: false },
		{ label: "Practice Arpeggios", done: false },
		{ label: "Ear Training", done: false },
	]);

	const newGoal = ref("");

	const addGoal = () => {
		if (newGoal.value.trim()) {
			goals.value.push({
				label: newGoal.value.trim(),
				done: false,
			});
			newGoal.value = "";
		}
	};
</script>

<template>
	<div class="space-y-7 lg:space-y-10">
		<!-- Header Section -->
		<div class="space-y-1 lg:space-y-3">
			<h1>{{ plan.title }}</h1>
			<div class="flex items-center gap-2 lg:gap-3 flex-wrap">
				<Label
					v-for="label in plan.labels"
					:key="label"
					:type="label"
				/>
			</div>
			<p class="text-text-grey">
				{{ plan.dateRange }}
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
						:link="journal.link"
						class="w-full max-w-none lg:max-w-none"
					/>
				</div>
			</div>

			<!-- Goals Column -->
			<div class="space-y-2 lg:space-y-6">
				<h2>Your Goals</h2>

				<div class="space-y-2 lg:space-y-3 pt-1">
					<div
						v-for="(goal, index) in goals"
						:key="index"
						class="flex items-center gap-3"
					>
						<UCheckbox v-model="goal.done" :label="goal.label" />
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
