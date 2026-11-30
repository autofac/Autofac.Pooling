// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Autofac.Builder;
using Autofac.Pooling.Tests.Common;
using Microsoft.Extensions.ObjectPool;

namespace Autofac.Pooling.Test;

public class RegistrationExtensionsTests
{
    private static IRegistrationBuilder<PooledComponent, ConcreteReflectionActivatorData, SingleRegistrationStyle> NullRegistration
        => null!;

    [Fact]
    public void PooledInstancePerLifetimeScope_BuilderWithoutCallbackContainer()
    {
        // Manually create a registration builder, then call AsPooled
        var regBuilder = RegistrationBuilder.ForType<PooledComponent>();

        Assert.Throws<NotSupportedException>(() => regBuilder.PooledInstancePerLifetimeScope());
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullPolicy()
    {
        var reg = new ContainerBuilder()
            .RegisterType<PooledComponent>()
            .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerLifetimeScope((IPooledRegistrationPolicy<PooledComponent>)null!));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullPolicyFactory()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerLifetimeScope(
                (Func<IComponentContext, IPooledRegistrationPolicy<PooledComponent>>)null!));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullPolicyFactoryWithProvider()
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
    public void PooledInstancePerLifetimeScope_NullProviderFactory()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerLifetimeScope(
                (Func<IComponentContext, ObjectPoolProvider>)null!));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullProviderFactoryWithPolicy()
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
    public void PooledInstancePerLifetimeScope_NullRegistration()
    {
        Assert.Throws<ArgumentNullException>(() => NullRegistration.PooledInstancePerLifetimeScope());
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullRegistrationWithMaximumRetained()
    {
        Assert.Throws<ArgumentNullException>(() => NullRegistration.PooledInstancePerLifetimeScope(8));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullRegistrationWithPolicy()
    {
        Assert.Throws<ArgumentNullException>(() => NullRegistration.PooledInstancePerLifetimeScope(new DefaultPooledRegistrationPolicy<PooledComponent>()));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullRegistrationWithPolicyAndProviderFactory()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullRegistration.PooledInstancePerLifetimeScope(
                ctx => new DefaultPooledRegistrationPolicy<PooledComponent>(),
                ctx => new DefaultObjectPoolProvider()));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullRegistrationWithPolicyFactory()
    {
        Assert.Throws<ArgumentNullException>(() => NullRegistration.PooledInstancePerLifetimeScope(ctx => new DefaultPooledRegistrationPolicy<PooledComponent>()));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_NullRegistrationWithProviderFactory()
    {
        Assert.Throws<ArgumentNullException>(() => NullRegistration.PooledInstancePerLifetimeScope(ctx => new DefaultObjectPoolProvider()));
    }

    [Fact]
    public void PooledInstancePerLifetimeScope_OnRelease()
    {
        var builder = new ContainerBuilder();

        builder.RegisterType<PooledComponent>()
               .PooledInstancePerLifetimeScope()
               .OnRelease(args => { });

        Assert.Throws<NotSupportedException>(() => builder.Build());
    }

    [Fact]
    [SuppressMessage("CA2000", "CA2000", Justification = "The container will dispose of the object.")]
    public void PooledInstancePerLifetimeScope_RegisterInstance()
    {
        var builder = new ContainerBuilder();

        var regBuilder = builder.RegisterInstance(new PooledComponent());

        Assert.Throws<NotSupportedException>(() => regBuilder.PooledInstancePerLifetimeScope());
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullPolicy()
    {
        var reg = new ContainerBuilder()
            .RegisterType<PooledComponent>()
            .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerMatchingLifetimeScope(
                (IPooledRegistrationPolicy<PooledComponent>)null!, "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullPolicyFactory()
    {
        var reg = new ContainerBuilder()
            .RegisterType<PooledComponent>()
            .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerMatchingLifetimeScope(
                null!,
                ctx => new DefaultObjectPoolProvider(),
                "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullPolicyFactoryWithoutProvider()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerMatchingLifetimeScope(
                (Func<IComponentContext, IPooledRegistrationPolicy<PooledComponent>>)null!,
                "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullProviderFactory()
    {
        var reg = new ContainerBuilder()
            .RegisterType<PooledComponent>()
            .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerMatchingLifetimeScope(
                ctx => new DefaultPooledRegistrationPolicy<PooledComponent>(),
                null!,
                "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullProviderFactoryWithoutPolicy()
    {
        var builder = new ContainerBuilder();

        var reg = builder.RegisterType<PooledComponent>()
                         .As<IPooledService>();

        Assert.Throws<ArgumentNullException>(() =>
            reg.PooledInstancePerMatchingLifetimeScope(
                (Func<IComponentContext, ObjectPoolProvider>)null!,
                "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullRegistration()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullRegistration.PooledInstancePerMatchingLifetimeScope("tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullRegistrationWithMaximumRetained()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullRegistration.PooledInstancePerMatchingLifetimeScope(8, "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullRegistrationWithPolicy()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullRegistration.PooledInstancePerMatchingLifetimeScope(
                new DefaultPooledRegistrationPolicy<PooledComponent>(), "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullRegistrationWithPolicyAndProviderFactory()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullRegistration.PooledInstancePerMatchingLifetimeScope(
                ctx => new DefaultPooledRegistrationPolicy<PooledComponent>(),
                ctx => new DefaultObjectPoolProvider(),
                "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullRegistrationWithPolicyFactory()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullRegistration.PooledInstancePerMatchingLifetimeScope(
                ctx => new DefaultPooledRegistrationPolicy<PooledComponent>(), "tag"));
    }

    [Fact]
    public void PooledInstancePerMatchingLifetimeScope_NullRegistrationWithProviderFactory()
    {
        Assert.Throws<ArgumentNullException>(() =>
            NullRegistration.PooledInstancePerMatchingLifetimeScope(
                ctx => new DefaultObjectPoolProvider(), "tag"));
    }
}
