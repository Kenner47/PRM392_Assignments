package com.example.prm.utils;

public interface ResultCallback<T> {
    void onSuccess(T data);

    void onError(String message);
}
