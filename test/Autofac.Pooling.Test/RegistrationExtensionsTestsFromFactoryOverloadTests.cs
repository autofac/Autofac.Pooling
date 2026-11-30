// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Pooling.Tests.Common;

namespace Autofac.Pooling.Test;

public class RegistrationExtensionsTestsFromFactoryOverloadTests
{
    [Fact]
    public void PolicyFactory_NullPolicyFactory()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerLifetimeScope(
                (Func<IComponentContext, IPooledRegistrationPolicy<PooledComponent>>)null!));
    }

    [Fact]
    public void PolicyFactory_NullPolicyFactoryWithMatchingScope()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerMatchingLifetimeScope(
                (Func<IComponentContext, IPooledRegistrationPolicy<PooledComponent>>)null!,
                "tag"));
    }
}
