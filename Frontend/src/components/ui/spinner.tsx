import * as React from "react"
import { cn } from "@/lib/utils"

interface SpinnerProps extends React.ComponentProps<"span"> {
  size?: "sm" | "lg"
  label?: string
}

function Spinner({ className, size = "sm", label, ...props }: SpinnerProps) {
  return (
    <span
      role={label ? "status" : undefined}
      aria-label={label}
      aria-hidden={label ? undefined : true}
      data-slot="spinner"
      className={cn("spinner", size === "lg" && "lg", className)}
      {...props}
    />
  )
}

export { Spinner }
