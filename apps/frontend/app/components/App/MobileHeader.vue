<script setup lang="ts">
	const supabase = useSupabaseClient();

	async function handleLogout() {
		await supabase.auth.signOut();
		navigateTo("/auth");
	}
</script>

<template>
	<header
		class="fixed top-0 inset-x-0 z-50 bg-bg flex items-center justify-between px-6 py-4 lg:hidden"
	>
		<!-- Logo -->
		<p class="text-2xl font-bold text-text leading-tight">Practevo</p>

		<!-- User avatar -->
		<UPopover>
			<UAvatar icon="i-lucide-user" class="bg-bg-tertiary" size="xl" />

			<template #content>
				<div class="p-1 w-full min-w-48">
					<UButton
						variant="ghost"
						icon="i-lucide-info"
						label="More info"
						class="w-full justify-start text-white"
						@click="navigateTo('/welcome')"
					/>
					<UButton
						color="error"
						variant="ghost"
						icon="i-lucide-log-out"
						label="Log out"
						class="w-full justify-start"
						@click="handleLogout"
					/>
				</div>
			</template>
		</UPopover>
	</header>
</template>
