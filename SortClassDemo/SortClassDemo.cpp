// SortClassDemo.cpp : 콘솔 응용 프로그램에 대한 진입점을 정의합니다.
//

#include "pch.h"
#include "Timer.h"

#include <iostream>
#include <stdlib.h>
using namespace std;

#define MAX 10000
#define STACK_SIZE  20000
#define BASE(i)     ((char*)base + (i)*width)

#define init_stack()      (top = -1)
#define push(t)           (stack[++top] = t)
#define pop()             (stack[top--])
#define is_stack_empty()  (top < 0)

enum DataPattern
{
	SORTED = 0,
	RANDOM = 1,
	HALFSORT = 2,
	REVERS = 3
};

typedef int(*FCMP)(const void*, const void*);
typedef void(*SORTFNC)(void*, size_t, size_t, FCMP);
typedef void(*ESFNC)(FILE*, FILE*, size_t, void*, size_t, FCMP);


class SortAlgorithm
{
public:
	static SortAlgorithm* CreateInstance() { return 0; }
	virtual void Sort(void *base, size_t nelem, size_t width, FCMP fcmp) = 0;
protected:
	SortAlgorithm() {}
};

class BubbleSort : public SortAlgorithm
{
public:
	static BubbleSort* CreateInstance() {
		if (pInstance_ == 0) pInstance_ = new BubbleSort;
		return pInstance_;
	}

	void Sort(void *base, size_t nelem, size_t width, FCMP fcmp);
protected:
	BubbleSort() {}
private:
	static BubbleSort *pInstance_;
};
BubbleSort* BubbleSort::pInstance_ = 0;

void BubbleSort::Sort(void *base, size_t nelem, size_t width, FCMP fcmp) {
	int i, j, s;
	void *t;
	t = malloc(width);
	for (i = 0; i < nelem - 1; i++)
	{
		s = 0;
		for (j = 1; j < nelem - i; j++)
		{
			if (fcmp(BASE(j - 1), BASE(j)) > 0)
			{
				memcpy(t, BASE(j - 1), width);
				memcpy(BASE(j - 1), BASE(j), width);
				memcpy(BASE(j), t, width);
				s = 1;
			}
		}
		if (s == 0) break;
	}
	free(t);
}

class SelectionSort : public SortAlgorithm
{
public:
	static SelectionSort* CreateInstance() {
		if (pInstance_ == 0) pInstance_ = new SelectionSort;
		return pInstance_;
	}

	void Sort(void *base, size_t nelem, size_t width, FCMP fcmp);
protected:
	SelectionSort() {}
private:
	static SelectionSort *pInstance_;
};
SelectionSort* SelectionSort::pInstance_ = 0;

void SelectionSort::Sort(void *base, size_t nelem, size_t width, FCMP fcmp) {
	void *min;
	int minindex;
	int i, j;

	min = malloc(width);
	for (i = 0; i < nelem - 1; i++)
	{
		minindex = i;
		memcpy(min, BASE(i), width);
		for (j = i + 1; j < nelem; j++)
		{
			if (fcmp(min, BASE(j)) > 0)
			{
				memcpy(min, BASE(j), width);
				minindex = j;
			}
		}
		memcpy(BASE(minindex), BASE(i), width);
		memcpy(BASE(i), min, width);
	}
	free(min);
}

class ShellSort : public SortAlgorithm
{
public:
	static ShellSort* CreateInstance() {
		if (pInstance_ == 0)
			pInstance_ = new ShellSort;
		return pInstance_;
	}

	void Sort(void *base, size_t nelem, size_t width, FCMP fcmp);
protected:
	ShellSort() {}
private:
	static ShellSort *pInstance_;
};
ShellSort* ShellSort::pInstance_ = 0;

void ShellSort::Sort(void *base, size_t nelem, size_t width, FCMP fcmp) {
	int i, j, k, h;
	void *v;
	v = malloc(width);
	for (h = 1; h < nelem; h = 3 * h + 1);
	for (h /= 3; h > 0; h /= 3)
	{
		for (i = 0; i < h; i++)
		{
			for (j = i + h; j < nelem; j += h)
			{
				memcpy(v, BASE(j), width);
				k = j;
				while (k > h - 1 && fcmp(BASE(k - h), v) > 0)
				{
					memcpy(BASE(k), BASE(k - h), width);
					k -= h;
				}
				memcpy(BASE(k), v, width);
			}
		}
	}
	free(v);
}

class SortManager
{
public:
	SortManager() {
		make_stack();
		make_data();
		pSortAlgorithm_ = BubbleSort::CreateInstance(); // default algorithm
	}

	int make_stack(void);
	void make_data(void);
	long sort_testnm(int n, int m);
	void sort_testn(int n);
	void sort_test(char *name);
	void set_array(int *a, int n, int m);
	int is_sorted(int *a, int n);
	static int intcmp(const void *a, const void *b);

	void SetSortAlgorithm(SortAlgorithm *pNewAlgorithm) {
		pSortAlgorithm_ = pNewAlgorithm;
	}

	void Sort(char* name) {
		SortManager::sort_test(name);
	}

private:
	SortAlgorithm *pSortAlgorithm_;
	int top;
	int *stack;
};

int SortManager::make_stack(void)
{
	if ((stack = (int *)malloc(sizeof(int)*STACK_SIZE)) == NULL)
		return 0;
	else
		return 1;
}

int SortManager::intcmp(const void *a, const void *b)
{
	return (*(int*)a - *(int*)b);
}

void SortManager::set_array(int *a, int n, int m)
{
	static const char *fname[] = { "ASCEND.DAT", "RANDOM.DAT", "HALFSORT.DAT", "DESCEND.DAT" };
	FILE *fp = NULL;

	if (m < SORTED || m > REVERS)
	{
		printf("Invalid data pattern: %d\n", m);
		return;
	}

	errno_t err = fopen_s(&fp, fname[m], "rb");
	if (err != 0 || fp == NULL)
	{
		printf("Cannot open file: %s\n", fname[m]);
		return;
	}

	size_t read_count = fread(a, sizeof(int), n, fp);
	fclose(fp);

	if (read_count != (size_t)n)
	{
		printf("Read error on file: %s (expected %d ints, got %zu)\n", fname[m], n, read_count);
	}
}

int SortManager::is_sorted(int *a, int n)
{
	int sorted = 1;
	int i;
	for (i = 0; i < n - 1; i++)
	{
		if (a[i] > a[i + 1])
			return !sorted;
	}
	return sorted;
}

long SortManager::sort_testnm(int n, int m)
{
	long t1, t2, t;
	int *a;
	if ((a = (int*)malloc(sizeof(int)*n)) == NULL)
	{
		printf("\nOut of Memory...");
		exit(1);
	}
	set_array(a, n, m);
	t1 = get_tick();
	pSortAlgorithm_->Sort(a, n, sizeof(int), intcmp);
	t2 = get_tick();
	t = diff_tick(t1, t2);
	if (!is_sorted(a, n))
		t = -1;
	free(a);
	return t;
}

void SortManager::sort_testn(int n)
{
	long t;
	int i;
	printf("\n    %6d", n);
	for (i = SORTED; i <= REVERS; i++)
	{
		t = sort_testnm(n, i);
		printf("  %10ld", t);
	}
}

void SortManager::sort_test(char *name)
{
	int n[] = { 10, 100, 500, 1000, 2000, 5000, 7000, 10000, -1 };
	int i = 0;
	printf("\n*** %s"
		"\n      N     Sorted      Random      Half-sorted Reversed"
		"\n    ------  ----------  ----------  ----------  ----------"
		, name);
	while (n[i] > 0)
		sort_testn(n[i++]);
	printf("\n");
}

void SortManager::make_data(void)
{
	FILE *fp;
	int i;

	fopen_s(&fp, "ASCEND.DAT", "wb");
	printf("\n Creating ascending file ...");
	for (i = 1; i <= MAX; i++)
		_putw(i, fp);
	fclose(fp);

	fopen_s(&fp, "DESCEND.DAT", "wb");
	printf("\n Creating descending file ...");
	for (i = MAX; i > 0; i--)
		_putw(i, fp);
	fclose(fp);

	fopen_s(&fp, "RANDOM.DAT", "wb");
	printf("\n Creating random file ...");
	for (i = 0; i < MAX; i++)
		_putw(rand() % MAX + 1, fp);
	fclose(fp);

	fopen_s(&fp, "HALFSORT.DAT", "wb");
	printf("\n Creating half-sorted file ...");
	for (i = 0; i < MAX; i++)
	{
		if (i % 3)
			_putw(rand() % MAX + 1, fp);
		else
			_putw(i, fp);
	}
	fclose(fp);
}

int _tmain(int argc, _TCHAR* argv[])
{
	SortManager sm;

	sm.Sort("BubbleSort"); // -- default sorting algorithm

	SelectionSort *pSelectionSort = SelectionSort::CreateInstance();
	sm.SetSortAlgorithm(pSelectionSort);
	sm.Sort("SelectionSort");

	ShellSort *pShellSort = ShellSort::CreateInstance();
	sm.SetSortAlgorithm(pShellSort);
	sm.Sort("ShellSort");

	return 0;
}
