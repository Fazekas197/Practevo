<script setup lang="ts">
	import { motion } from "motion-v";
	import type { PlanAnalytics } from "~/types/analytics";

	const props = defineProps<{
		analytics: PlanAnalytics | null;
		loading: boolean;
	}>();

	// Chart theme colors from main.css
	const COLORS = {
		primary: "#7c3aed",
		secondary: "#c0c1ff",
		tertiary: "#ffb783",
		textGrey: "#a0a0a0",
		bgTertiary: "#2a2a2a",
		bgSecondary: "#1c1b1b",
	};

	const JOURNAL_TYPE_COLORS: Record<string, string> = {
		CoreConcepts: COLORS.primary,
		Application: COLORS.secondary,
		Creativity: COLORS.tertiary,
	};

	// Time by Study Area — horizontal bar chart
	const studyAreaOption = computed(() => {
		if (!props.analytics) return {};
		const entries = Object.entries(props.analytics.time_by_study_area);
		if (entries.length === 0) return {};

		const names = entries.map(([name]) => name);
		const values = entries.map(([, val]) => val);
		const colors = names.map(
			(name) => JOURNAL_TYPE_COLORS[name] || useHashColor(name).text,
		);

		return {
			tooltip: {
				trigger: "axis",
				axisPointer: { type: "shadow" },
				backgroundColor: COLORS.bgSecondary,
				borderColor: COLORS.bgTertiary,
				textStyle: { color: "#fff" },
			},
			grid: {
				left: 10,
				right: 30,
				top: 10,
				bottom: 10,
				containLabel: true,
			},
			xAxis: {
				type: "value",
				axisLabel: { color: COLORS.textGrey, fontSize: 12 },
				axisLine: { show: false },
				splitLine: { lineStyle: { color: COLORS.bgTertiary } },
			},
			yAxis: {
				type: "category",
				data: names,
				axisLabel: { color: COLORS.textGrey, fontSize: 12 },
				axisLine: { show: false },
				axisTick: { show: false },
			},
			series: [
				{
					type: "bar",
					data: values.map((v, i) => ({
						value: v,
						itemStyle: {
							color: colors[i],
							borderRadius: [0, 4, 4, 0],
						},
					})),
					barMaxWidth: 28,
				},
			],
		};
	});

	// Time by Journal Type — donut chart
	const journalTypeOption = computed(() => {
		if (!props.analytics) return {};
		const entries = Object.entries(props.analytics.time_by_journal_type);
		if (entries.length === 0) return {};

		return {
			tooltip: {
				trigger: "item",
				backgroundColor: COLORS.bgSecondary,
				borderColor: COLORS.bgTertiary,
				textStyle: { color: "#fff" },
			},
			legend: {
				bottom: 0,
				textStyle: { color: COLORS.textGrey, fontSize: 12 },
				itemWidth: 12,
				itemHeight: 12,
				itemGap: 16,
			},
			series: [
				{
					type: "pie",
					radius: ["45%", "70%"],
					center: ["50%", "45%"],
					avoidLabelOverlap: true,
					label: { show: false },
					data: entries.map(([name, val]) => ({
						name,
						value: val,
						itemStyle: {
							color: JOURNAL_TYPE_COLORS[name] || COLORS.primary,
						},
					})),
				},
			],
		};
	});

	// Sessions by Week — vertical bar chart
	const sessionsByWeekOption = computed(() => {
		if (!props.analytics) return {};
		const entries = Object.entries(props.analytics.sessions_by_week);
		if (entries.length === 0) return {};

		// Sort by week key
		entries.sort(([a], [b]) => a.localeCompare(b));

		const weeks = entries.map(([week]) => week);
		const times = entries.map(([, time]) => time);

		return {
			tooltip: {
				trigger: "axis",
				axisPointer: { type: "shadow" },
				backgroundColor: COLORS.bgSecondary,
				borderColor: COLORS.bgTertiary,
				textStyle: { color: "#fff" },
				valueFormatter: (value: any) => `${value} min`,
			},
			grid: {
				left: 10,
				right: 10,
				top: 10,
				bottom: 10,
				containLabel: true,
			},
			xAxis: {
				type: "category",
				data: weeks,
				axisLabel: {
					color: COLORS.textGrey,
					fontSize: 11,
					rotate: weeks.length > 6 ? 30 : 0,
				},
				axisLine: { lineStyle: { color: COLORS.bgTertiary } },
				axisTick: { show: false },
			},
			yAxis: {
				type: "value",
				minInterval: 1,
				axisLabel: { color: COLORS.textGrey, fontSize: 12 },
				axisLine: { show: false },
				splitLine: { lineStyle: { color: COLORS.bgTertiary } },
			},
			series: [
				{
					type: "bar",
					data: times,
					itemStyle: {
						color: COLORS.secondary,
						borderRadius: [4, 4, 0, 0],
					},
					barMaxWidth: 32,
				},
			],
		};
	});

	const hasStudyAreaData = computed(
		() =>
			props.analytics &&
			Object.keys(props.analytics.time_by_study_area).length > 0,
	);
	const hasJournalTypeData = computed(
		() =>
			props.analytics &&
			Object.keys(props.analytics.time_by_journal_type).length > 0,
	);
	const hasWeekData = computed(
		() =>
			props.analytics &&
			Object.keys(props.analytics.sessions_by_week).length > 0,
	);
</script>

<template>
	<!-- Loading State -->
	<div v-if="loading" class="space-y-6">
		<div class="grid grid-cols-2 lg:grid-cols-4 gap-3 lg:gap-4">
			<USkeleton v-for="i in 4" :key="i" class="h-24 lg:h-28" />
		</div>
		<div class="grid grid-cols-1 lg:grid-cols-3 gap-4">
			<USkeleton v-for="i in 3" :key="i" class="h-56 lg:h-64" />
		</div>
	</div>

	<!-- Analytics Content -->
	<div v-else-if="analytics" class="space-y-6 lg:space-y-8">
		<!-- Stat Cards -->
		<div class="grid grid-cols-2 lg:grid-cols-4 gap-3 lg:gap-4">
			<motion.div
				class="p-4 bg-bg-secondary rounded-xl space-y-1"
				:initial="{ opacity: 0, y: 15 }"
				:animate="{ opacity: 1, y: 0 }"
				:transition="{ duration: 0.3, delay: 0 * 0.05 }"
			>
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
				>
					Total Time
				</p>
				<p class="text-lg lg:text-2xl text-text font-bold">
					{{ analytics.total_practice_time }}
					<span
						class="text-text-grey text-sm lg:text-base font-normal"
						>min</span
					>
				</p>
			</motion.div>

			<motion.div
				class="p-4 bg-bg-secondary rounded-xl space-y-1"
				:initial="{ opacity: 0, y: 15 }"
				:animate="{ opacity: 1, y: 0 }"
				:transition="{ duration: 0.3, delay: 1 * 0.05 }"
			>
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
				>
					Sessions
				</p>
				<p class="text-lg lg:text-2xl text-text font-bold">
					{{ analytics.session_count }}
				</p>
			</motion.div>

			<motion.div
				class="p-4 bg-bg-secondary rounded-xl space-y-1"
				:initial="{ opacity: 0, y: 15 }"
				:animate="{ opacity: 1, y: 0 }"
				:transition="{ duration: 0.3, delay: 2 * 0.05 }"
			>
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
				>
					Avg Duration
				</p>
				<p class="text-lg lg:text-2xl text-text font-bold">
					{{ analytics.average_session_duration }}
					<span
						class="text-text-grey text-sm lg:text-base font-normal"
						>min</span
					>
				</p>
			</motion.div>

			<motion.div
				class="p-4 bg-bg-secondary rounded-xl space-y-1"
				:initial="{ opacity: 0, y: 15 }"
				:animate="{ opacity: 1, y: 0 }"
				:transition="{ duration: 0.3, delay: 3 * 0.05 }"
			>
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
				>
					Goals
				</p>
				<p class="text-lg lg:text-2xl text-text font-bold">
					{{ analytics.objectives_completed }}
					<span
						class="text-text-grey text-base lg:text-lg font-normal"
						>/ {{ analytics.objectives_total }}</span
					>
				</p>
			</motion.div>
		</div>

		<!-- Charts -->
		<div class="grid grid-cols-1 lg:grid-cols-3 gap-4 lg:gap-6">
			<!-- Time by Study Area -->
			<div class="p-4 lg:p-5 bg-bg-secondary rounded-xl space-y-3">
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
				>
					Practice Time by Study Area
				</p>
				<div v-if="hasStudyAreaData" class="h-48 lg:h-56">
					<VChart
						:option="studyAreaOption"
						autoresize
						class="w-full h-full"
					/>
				</div>
				<p v-else class="text-text-grey text-sm">No data available</p>
			</div>

			<!-- Time by Journal Type -->
			<div class="p-4 lg:p-5 bg-bg-secondary rounded-xl space-y-3">
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
				>
					Practice Time by Journal Type
				</p>
				<div v-if="hasJournalTypeData" class="h-48 lg:h-56">
					<VChart
						:option="journalTypeOption"
						autoresize
						class="w-full h-full"
					/>
				</div>
				<p v-else class="text-text-grey text-sm">No data available</p>
			</div>

			<!-- Sessions by Week -->
			<div class="space-y-4 p-4 lg:p-6 rounded-2xl bg-bg-secondary">
				<p
					class="font-extrabold lg:font-bold text-xs lg:text-sm text-text-grey uppercase tracking-wider"
				>
					Weekly Practice Time
				</p>
				<div v-if="hasWeekData" class="h-48 lg:h-56">
					<VChart
						:option="sessionsByWeekOption"
						autoresize
						class="w-full h-full"
					/>
				</div>
				<p v-else class="text-text-grey text-sm">No data available</p>
			</div>
		</div>
	</div>

	<!-- No Analytics -->
	<p v-else class="text-text-grey text-sm">
		No analytics data available for this plan.
	</p>
</template>
