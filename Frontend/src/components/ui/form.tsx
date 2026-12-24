import * as React from "react"
import { cn } from "@/lib/utils"

function Form({ className, ...props }: React.ComponentProps<"form">) {
  return (
    <form
      data-slot="form"
      noValidate
      className={cn("form", className)}
      {...props}
    />
  )
}

function FormActions({ className, ...props }: React.ComponentProps<"div">) {
  return (
    <div
      data-slot="form-actions"
      className={cn("actions-row", className)}
      {...props}
    />
  )
}

function FormFooter({ className, ...props }: React.ComponentProps<"div">) {
  return (
    <div
      data-slot="form-footer"
      className={cn("form-foot", className)}
      {...props}
    />
  )
}

export { Form, FormActions, FormFooter }
