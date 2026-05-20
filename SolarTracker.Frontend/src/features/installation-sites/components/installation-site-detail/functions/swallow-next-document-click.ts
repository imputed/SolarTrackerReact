export function swallowNextDocumentClick() {
  const swallow = (event: MouseEvent) => {
    event.stopPropagation();
    event.preventDefault();
  };

  document.addEventListener("click", swallow, { capture: true, once: true });
}
