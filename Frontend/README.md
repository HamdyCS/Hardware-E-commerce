# Frontend

React + Vite + TypeScript frontend for the Hardware E-commerce Platform.

## Stack

- React 19 + TypeScript + Vite 8
- Tailwind CSS v4 (`@tailwindcss/vite`, CSS-first config in `src/index.css`)
- shadcn/ui (`radix-nova` style, RTL-ready config in `components.json`)
- Redux Toolkit + React Redux (`src/store`)
- react-icons

## Scripts

```bash
npm run dev      # start Vite dev server
npm run build    # type-check with tsc -b, then build
npm run lint     # run oxlint
npm run preview  # preview the production build
```

## Notes

- Import via the `@/` alias (maps to `src/`).
- `src/store/index.ts` is the Redux store; typed hooks live in `src/store/hooks.ts`.
- No feature screens are implemented yet. Before any new feature, create and get approval for a standalone prototype under `Prototypes/` (inside `Frontend/`) as required by root `AGENTS.md`. Product brief and design system live at `PRODUCT.md` and `DESIGN.md` in this folder.
- shadcn/ui components are generated under `src/components/ui/`. This scaffold includes the base `Button`.
