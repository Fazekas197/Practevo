// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
	compatibilityDate: "2025-07-15",
	future: {
		compatibilityVersion: 4,
	},
	srcDir: "app",
	devtools: { enabled: true },
	modules: ["@nuxt/ui", "@pinia/nuxt", "@nuxtjs/supabase"],
	css: ["~/assets/css/main.css"],
	ui: {
		colorMode: false,
	},
	vite: {
		ssr: {
			noExternal: [
				"vue",
				"vue-router",
				"@vue/runtime-core",
				"@vue/reactivity",
				"@vue/shared",
			],
		},
	},
});
