export function TrackPageView(customTitle?: string) {
  return (
    target: any,
    propertyKey: string,
    propertyDescriptor: PropertyDescriptor
  ) => {
    customTitle = customTitle || `${target.constructor.name}#${propertyKey}()`;

    const func = propertyDescriptor.value;
    propertyDescriptor.value = function (this: any, ...args: any[]) {
      if (!this || !this.matomoTracker || typeof this.matomoTracker.trackPageView !== 'function') {
        throw new Error('TrackPageView decorator requires MatomoTracker on component instance.');
      }

      this.matomoTracker.trackPageView(customTitle);
      func.apply(this, args);
    };
  };
}
