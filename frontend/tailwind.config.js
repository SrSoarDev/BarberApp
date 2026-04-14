/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      fontFamily: {
        sans: ['Outfit', 'sans-serif'],
      },
      colors: {
        brand: {
          50:  '#f0f4ff',
          100: '#dce5fd',
          200: '#b9cbfa',
          300: '#87a4f6',
          400: '#5a7cf0',
          500: '#3858e8',
          600: '#2a3fd4',
          700: '#2231b9',
          800: '#1e2a96',
          900: '#1d2875',
          950: '#121549',
        },
        surface: {
          DEFAULT: '#0f0f14',
          1: '#16161f',
          2: '#1e1e2a',
          3: '#252535',
          4: '#2d2d42',
        }
      },
      backgroundImage: {
        'radial-glow': 'radial-gradient(ellipse at top, #2a2a4a 0%, #0f0f14 70%)',
      },
      boxShadow: {
        'brand-glow': '0 0 20px -4px rgba(88, 122, 240, 0.35)',
        'card': '0 4px 24px rgba(0,0,0,0.3)',
      },
      animation: {
        'fade-in': 'fadeIn 0.3s ease-out',
        'slide-up': 'slideUp 0.35s ease-out',
        'pulse-subtle': 'pulseSubtle 2s ease-in-out infinite',
      },
      keyframes: {
        fadeIn: { '0%': { opacity: '0' }, '100%': { opacity: '1' } },
        slideUp: { '0%': { opacity: '0', transform: 'translateY(12px)' }, '100%': { opacity: '1', transform: 'translateY(0)' } },
        pulseSubtle: { '0%, 100%': { opacity: '0.8' }, '50%': { opacity: '1' } },
      },
    },
  },
  plugins: [],
}

