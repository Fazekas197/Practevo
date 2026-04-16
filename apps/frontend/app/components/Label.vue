<template>
	<div
		class="px-3 py-1 rounded-full capitalize inline-flex items-center"
		:style="{
			backgroundColor: colors.bg,
		}"
	>
		<p class="font-bold text-xs lg:text-sm" :style="{ color: colors.text }">
			{{ type }}
		</p>
	</div>
</template>

<script setup lang="ts">
	const props = withDefaults(
		defineProps<{
			type: string;
		}>(),
		{
			type: "technique",
		},
	);

	const colors = computed(() => useHashColor(props.type));
</script>
