<script setup lang="ts">
	const props = withDefaults(
		defineProps<{
			month?: string;
			day?: number;
			title?: string;
			instrument?: string;
			time?: string;
			id?: number;
			planId?: number;
		}>(),
		{
			month: "OCT",
			day: 24,
			title: "Core Concepts",
			instrument: "Guitar",
			time: "45m",
			id: 1,
			planId: 1,
		},
	);
</script>

<template>
	<NuxtLink
		:to="`/plans/${planId}/journals/${id}`"
		class="p-3 lg:p-6 bg-bg-secondary rounded-xl lg:rounded-2xl lg:max-w-md flex items-center gap-x-3 lg:gap-x-6"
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
			<p class="text-text-grey">{{ instrument }} • {{ time }}</p>
		</div>
	</NuxtLink>
</template>
