using ERS.Localization;
using Microsoft.Extensions.Localization;
using System;
using System.Globalization;
using Volo.Abp;
using Volo.Abp.Domain.Services;
using Volo.Abp.Localization;

namespace ERS.DomainServices
{
    /// <summary>
    /// DomainService 共用基底（本地化／格式化）
    /// </summary>
    public class CommonDomainService : DomainService
    {
        /// <summary>
        /// 延遲取得字串本地化工廠
        /// </summary>
        protected IStringLocalizerFactory StringLocalizerFactory => LazyServiceProvider.LazyGetRequiredService<IStringLocalizerFactory>();

        /// <summary>
        /// 目前 LocalizationResource 對應的本地化物件
        /// </summary>
        protected IStringLocalizer L
        {
            get
            {
                if (_localizer == null)
                {
                    _localizer = CreateLocalizer();
                }
                return _localizer;
            }
        }

        private IStringLocalizer _localizer;

        /// <summary>
        /// 本地化資源型別（變更時會重建 L）
        /// </summary>
        protected Type LocalizationResource
        {
            get => _localizationResource;
            set
            {
                _localizationResource = value;
                _localizer = null;
            }
        }

        private Type _localizationResource = typeof(ERSResource);

        /// <summary>
        /// 可空 decimal 格式化為兩位小數字串（null 回傳 null）
        /// </summary>
        protected static string FormatNullableDecimal(decimal? value)
        {
            if (value == null)
            {
                return null;
            }

            return value.Value.ToString("0.00", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 依 LocalizationResource 或 ABP 預設資源建立 IStringLocalizer
        /// </summary>
        protected virtual IStringLocalizer CreateLocalizer()
        {
            if (LocalizationResource != null)
            {
                return StringLocalizerFactory.Create(LocalizationResource);
            }
            var localizer = StringLocalizerFactory.CreateDefaultOrNull();
            if (localizer == null)
            {
                throw new AbpException($"Set {nameof(LocalizationResource)} or define the default localization resource type (by configuring the {nameof(AbpLocalizationOptions)}.{nameof(AbpLocalizationOptions.DefaultResourceType)}) to be able to use the {nameof(L)} object!");
            }
            return localizer;
        }
    }
}
