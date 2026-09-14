export function MatomoSetUserid(customTitle?: string) {
  return (
    target: any,
    propertyKey: string,
    propertyDescriptor: PropertyDescriptor
  ) => {
    customTitle = customTitle || `${target.constructor.name}#${propertyKey}()`;

    const func = propertyDescriptor.value;
    propertyDescriptor.value = function (this: any, ...args: any[]) {
      if (!this || !this.matomoTracker || typeof this.matomoTracker.setUserId !== 'function') {
        throw new Error('MatomoSetUserid decorator requires MatomoTracker on component instance.');
      }

      this.matomoTracker.setUserId(customTitle);
      func.apply(this, args);
    };
  };
}
