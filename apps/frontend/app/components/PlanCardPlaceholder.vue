<script setup lang="ts">
	withDefaults(
		defineProps<{
			message?: string;
			linkText?: string;
			to?: string | object;
		}>(),
		{
			message: "There are no plans.",
			linkText: "Click here to create one",
			to: "/plans/add",
		},
	);
</script>

<template>
	<NuxtLink
		:to="to"
		class="plan-placeholder group flex flex-col items-center justify-center gap-4 rounded-2xl border-2 border-dashed border-bg-tertiary p-10 lg:p-14 transition-all duration-300 hover:border-text-grey/50 hover:bg-bg-secondary/30 cursor-pointer min-w-70"
	>
		<div
			class="flex items-center justify-center p-4 rounded-xl bg-bg-tertiary/60 transition-transform duration-300 group-hover:scale-110"
		>
			<UIcon
				name="i-lucide:plus"
				class="size-7 text-text-grey transition-colors duration-300 group-hover:text-secondary"
			/>
		</div>

		<div class="text-center space-y-1">
			<p class="text-text-grey text-base lg:text-lg font-medium">
				{{ message }}
			</p>
			<p
				class="text-text-grey/80 text-sm lg:text-base transition-colors duration-300 group-hover:text-text"
			>
				{{ linkText }}
			</p>
		</div>
	</NuxtLink>
</template>
