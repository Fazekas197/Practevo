<script setup lang="ts">
	import { motion } from "motion-v";
	const props = withDefaults(
		defineProps<{
			created_at?: string;
			total_time?: number;
			title?: string;
			instrument?: string;
			to: string | object;
		}>(),
		{
			created_at: "23.04.2026",
			title: "Core Concepts",
			instrument: "Guitar",
			total_time: 45,
		},
	);

	// 1. Safely parse the date string into a Date object
	const parsedDate = computed(() => {
		if (!props.created_at) return null;

		const formated_date = formatDate(props.created_at);

		// Handle "DD.MM.YYYY" format (like your default value)
		if (formated_date.includes(".")) {
			const [d, m, y] = formated_date.split(".");
			return new Date(`${y}-${m}-${d}`);
		}

		// Handle standard "YYYY-MM-DD" format just in case your real data uses it
		return new Date(formated_date);
	});

	// 2. Format the Month to a 3-letter uppercase string (e.g., "OCT")
	const month = computed(() => {
		if (!parsedDate.value || isNaN(parsedDate.value.getTime())) return "";

		// 'short' returns "Oct", so we chain .toUpperCase() to get "OCT"
		return parsedDate.value
			.toLocaleString("en-US", { month: "short" })
			.toUpperCase();
	});

	// 3. Extract the Day
	const day = computed(() => {
		if (!parsedDate.value || isNaN(parsedDate.value.getTime())) return "";

		// '2-digit' ensures days 1-9 have a leading zero (e.g., "05").
		// Change to 'numeric' if you just want "5".
		return parsedDate.value.toLocaleString("en-US", { day: "2-digit" });
	});
</script>

<template>
	<NuxtLink
		:to="to"
		class="block"
	>
		<motion.div
			class="p-3 lg:p-6 bg-bg-secondary rounded-xl lg:rounded-2xl lg:max-w-md flex items-center gap-x-3 lg:gap-x-6"
			:whileHover="{ scale: 1.02, y: -2 }"
			:whileTap="{ scale: 0.98 }"
			:transition="{ duration: 0.2 }"
		>
			<div class="w-fit">
				<p
					class="text-center capitalize font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey"
				>
					{{ month }}
				</p>
				<p class="text-center text-text text-2xl lg:text-3xl">{{ day }}</p>
			</div>

			<div class="w-0.5 self-stretch bg-bg-tertiary rounded-full"></div>

			<div>
				<h3>{{ title }}</h3>
				<p class="text-text-grey">{{ instrument }} • {{ total_time }}m</p>
			</div>
		</motion.div>
	</NuxtLink>
</template>
