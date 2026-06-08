<script setup lang="ts">
defineProps<{
	part?: "left" | "right";
}>();
</script>

<template>
	<template v-if="part === 'left'">
		<slot name="left" />
	</template>
	<template v-else-if="part === 'right'">
		<slot name="right" />
	</template>
</template>
