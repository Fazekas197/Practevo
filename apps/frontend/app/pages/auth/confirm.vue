<script setup lang="ts">
const user = useSupabaseUser()

// Get redirect path from cookies
const cookieName = useRuntimeConfig().public.supabase.cookieName
const redirectPath = useCookie(`${cookieName}-redirect-path`).value

watch(user, () => {
  if (user.value) {
      // Clear cookie
      useCookie(`${cookieName}-redirect-path`).value = null
      // Redirect to path
      return navigateTo(redirectPath || '/');
  }
}, { immediate: true })
</script>

<template>
  <div class="flex items-center justify-center h-screen w-full">
    <div class="flex flex-col items-center gap-4">
      <UIcon name="i-heroicons-arrow-path" class="w-8 h-8 animate-spin text-primary" />
      <p class="text-text-grey font-medium text-lg">Waiting for login...</p>
    </div>
  </div>
</template>
