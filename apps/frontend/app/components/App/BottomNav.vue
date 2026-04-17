<script setup lang="ts">
	const { items } = useNavItems();
	const route = useRoute();
</script>

<template>
	<nav class="fixed bottom-0 inset-x-0 z-50 bg-bg-secondary lg:hidden">
		<div class="flex justify-between items-center py-4 px-6">
			<NuxtLink
				v-for="item in items"
				:key="item.to"
				:to="item.to"
				class="flex flex-col items-center gap-1.5 transition-colors"
				:class="
					route.path === item.to
						? 'text-secondary'
						: 'text-text-grey hover:text-text-secondary'
				"
			>
				<UIcon :name="item.icon" class="size-6" />
				<span class="text-sm font-medium">{{ item.label }}</span>
			</NuxtLink>
		</div>
	</nav>
</template>
