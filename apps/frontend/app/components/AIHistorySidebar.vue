<script setup lang="ts">
	// Placeholder conversations — replace with real data later
	const conversations = [
		{
			id: 1,
			title: "Arpeggio Latency Analysis",
			preview: "Analyzing micro-latency in C-Major...",
			time: "Now",
		},
		{
			id: 2,
			title: "Syncopated Rhythm Flow",
			preview: "Practice plan for 4/4 syncopation...",
			time: "2h ago",
		},
		{
			id: 3,
			title: "Finger Stretching Basics",
			preview: "Warmup routines for small hands...",
			time: "Yesterday",
		},
		{
			id: 4,
			title: "Scale Speed Optimization",
			preview: "Reaching 140 BPM comfortably...",
			time: "Oct 12",
		},
	];
</script>

<template>
	<aside
		class="px-6 py-4 hidden lg:flex flex-col shrink-0 bg-bg-black fixed right-0 top-0 h-dvh z-10"
	>
		<!-- Header -->
		<div class="px-5 pt-6 pb-4">
			<p
				class="text-xs font-semibold tracking-widest uppercase text-text-grey"
			>
				Recent Discussions
			</p>
		</div>

		<!-- Conversation list -->
		<div class="flex-1 overflow-y-auto px-2 space-y-1">
			<NuxtLink
				v-for="conv in conversations"
				:key="conv.id"
				to="/"
				class="group flex flex-col gap-1 w-72 xl:w-80 p-4 rounded-xl transition-colors hover:bg-bg-tertiary/50 cursor-pointer"
			>
				<div class="flex items-center justify-between">
					<p
						class="text-sm font-semibold text-text truncate leading-tight"
					>
						{{ conv.title }}
					</p>
					<span class="text-xs text-text-grey shrink-0 tabular-nums">
						{{ conv.time }}
					</span>
				</div>
				<p class="text-xs text-text-grey truncate leading-relaxed">
					{{ conv.preview }}
				</p>
			</NuxtLink>
		</div>
	</aside>
</template>
