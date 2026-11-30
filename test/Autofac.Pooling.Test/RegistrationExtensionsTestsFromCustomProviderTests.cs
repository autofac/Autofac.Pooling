// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Pooling.Tests.Common;
using Microsoft.Extensions.ObjectPool;

namespace Autofac.Pooling.Test;

public class RegistrationExtensionsTestsFromCustomProviderTests
{
    [Fact]
    public void Provider_NullProviderFactory()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerLifetimeScope(
                (Func<IComponentContext, ObjectPoolProvider>)null!));
    }

    [Fact]
    public void Provider_NullProviderFactoryWithPolicy()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerLifetimeScope(
                ctx => new DefaultPooledRegistrationPolicy<PooledComponent>(),
                null!));
    }

    [Fact]
    public void Provider_NullPolicyFactoryWithProvider()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerLifetimeScope(
                null!,
                ctx => new TrackingObjectPoolProvider()));
    }

    [Fact]
    public void Provider_NullProviderFactoryWithMatchingScope()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerMatchingLifetimeScope(
                (Func<IComponentContext, ObjectPoolProvider>)null!,
                "tag"));
    }
}
