import * as React from "react"
import { cn } from "@/lib/utils"

function Label({ className, ...props }: React.ComponentProps<"label">) {
  return (
    <label
      data-slot="label"
      className={cn(
        "text-[0.8125rem] leading-none font-semibold text-foreground select-none",
        className,
      )}
      {...props}
    />
  )
}

export { Label }
