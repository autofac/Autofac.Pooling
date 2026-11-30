// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Core;
using Autofac.Pooling.Tests.Common;
using Microsoft.Extensions.ObjectPool;

namespace Autofac.Pooling.Test;

public class PoolActivatorTests
{
    [Fact]
    public void Ctor_NoProviderFactory()
    {
        // The provider factory may be omitted; the default provider is used.
        using var activator = new PoolActivator<PooledComponent>(
            new UniqueService(),
            _ => new DefaultPooledRegistrationPolicy<PooledComponent>());

        Assert.Equal(typeof(PooledComponent), activator.LimitType);
    }

    [Fact]
    public void Ctor_NullPolicyFactory()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new PoolActivator<PooledComponent>(
                new UniqueService(),
                null!));
    }

    [Fact]
    public void Ctor_NullService()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new PoolActivator<PooledComponent>(
                null!,
                _ => new DefaultPooledRegistrationPolicy<PooledComponent>()));
    }

    [Fact]
    public void LimitType_ProviderFactorySupplied()
    {
        using var activator = new PoolActivator<PooledComponent>(
            new UniqueService(),
            _ => new DefaultPooledRegistrationPolicy<PooledComponent>(),
            _ => new DefaultObjectPoolProvider());

        Assert.Equal(typeof(PooledComponent), activator.LimitType);
    }
}
