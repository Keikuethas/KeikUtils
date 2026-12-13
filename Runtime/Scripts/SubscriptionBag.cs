using System;
using System.Collections.Generic;

/// <summary>
/// Утилита для управления подписками на события
/// </summary>
public sealed class SubscriptionBag
{
    private readonly List<Action> unsubscribeActions = new();

    /// <summary>
    /// Подписывает указанный <paramref name="handler"/> на событие и запоминает
    /// соответствующее действие отписки для последующего вызова <see cref="Clear"/>.
    /// </summary>
    /// <param name="subscribe">
    /// Действие, выполняющее подписку. Должно подписать переданный ему обработчик
    /// на целевое событие, например <c>h => SomeEvent += h</c>.
    /// </param>
    /// <param name="unsubscribe">
    /// Действие, выполняющее отписку. Должно отписать переданный ему обработчик,
    /// например <c>h => SomeEvent -= h</c>. Вызывается не сразу, а при
    /// <see cref="Clear"/>.
    /// </param>
    /// <param name="handler">Обработчик, который нужно подписать на событие.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="subscribe"/>, <paramref name="unsubscribe"/> или
    /// <paramref name="handler"/> равен <c>null</c>.
    /// </exception>
    /// <example>
    /// Подписка на событие <c>OnMove</c> с возможностью последующей массовой отписки:
    /// <code>
    /// sb.Add(
    ///     h => OnMove += h,
    ///     h => OnMove -= h,
    ///     Move);
    /// // позже:
    /// sb.Clear();
    /// </code>
    /// </example>
    public void Add(Action<Action> subscribe, Action<Action> unsubscribe, Action handler)
    {
        if (subscribe == null) throw new ArgumentNullException(nameof(subscribe));
        if (unsubscribe == null) throw new ArgumentNullException(nameof(unsubscribe));
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        subscribe(handler);
        unsubscribeActions.Add(() => unsubscribe(handler));
    }

    /// <summary>
    /// Подписывает указанный <paramref name="handler"/> с параметром <typeparamref name="T"/> 
    /// на событие и запоминает соответствующее действие отписки для последующего вызова <see cref="Clear"/>.
    /// </summary>
    /// <param name="subscribe">
    /// Действие, выполняющее подписку. Должно подписать переданный ему обработчик
    /// на целевое событие, например <c>h => SomeEvent += h</c>.
    /// </param>
    /// <param name="unsubscribe">
    /// Действие, выполняющее отписку. Должно отписать переданный ему обработчик,
    /// например <c>h => SomeEvent -= h</c>. Вызывается не сразу, а при
    /// <see cref="Clear"/>.
    /// </param>
    /// <param name="handler">Обработчик, который нужно подписать на событие.</param>
    /// <typeparam name="T">Тип аргумента события.</typeparam>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="subscribe"/>, <paramref name="unsubscribe"/> или
    /// <paramref name="handler"/> равен <c>null</c>.
    /// </exception>
    /// <example>
    /// Подписка на событие <c>OnMove</c> с возможностью последующей массовой отписки:
    /// <code>
    /// sb.Add<float>(
    ///     h => OnMove += h,
    ///     h => OnMove -= h,
    ///     Move);
    /// // позже:
    /// sb.Clear();
    /// </code>
    /// </example>
    public void Add<T>(Action<Action<T>> subscribe, Action<Action<T>> unsubscribe, Action<T> handler)
    {
        if (subscribe == null) throw new ArgumentNullException(nameof(subscribe));
        if (unsubscribe == null) throw new ArgumentNullException(nameof(unsubscribe));
        if (handler == null) throw new ArgumentNullException(nameof(handler));

        subscribe(handler);
        unsubscribeActions.Add(() => unsubscribe(handler));
    }

    /// <summary>
    /// Отменить все подписки
    /// </summary>
    /// <param name="exceptionHandler">Обработчик исключения при отписке</param>
    public void Clear(Action<Exception> exceptionHandler = null)
    {
        foreach (Action action in unsubscribeActions)
            try {action();} catch(Exception e) {exceptionHandler?.Invoke(e);}
        unsubscribeActions.Clear();
    }
}