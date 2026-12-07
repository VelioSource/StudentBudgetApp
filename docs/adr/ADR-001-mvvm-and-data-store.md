# ADR-001: MVVM and IDataStore

**Status:** Accepted

## Problem

The app has to use MVVM. In the first version some logic was in the code-behind of the pages, and the mock data was static. That made it hard to switch to the API later.

## Decision

- Every page has its own ViewModel. Buttons use commands and fields use bindings.
- We use CommunityToolkit.Mvvm (`[ObservableProperty]` and `[RelayCommand]`), so we write less code.
- ViewModels get their data from the interface `IDataStore`. There are two versions:
  - `MockDataStore` with test data
  - `ApiDataStore` that calls the API

## Result

- Changing from mock data to the API was only one line in `MauiProgram.cs`.
- The code-behind of the pages is almost empty.
