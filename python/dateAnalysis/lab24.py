# -*- coding: utf-8 -*-
import matplotlib.pyplot as plt
# 第四题：支出饼状图（三种展示方式）
# 防止中文乱码
plt.rcParams['font.sans-serif'] = ['SimHei']  # 中文字体
plt.rcParams['axes.unicode_minus'] = False    # 负号正常显示
# 模拟十月份支出数据
expenses = {
    '饮食': 1200,
    '住宿': 1500,
    '交通': 300,
    '学习': 400,
    '娱乐': 200,
    '其他': 300
}

categories = list(expenses.keys())
amounts = list(expenses.values())
total_expense = sum(amounts)

# 方式1：普通饼图
plt.figure(figsize=(6, 6))
plt.pie(amounts, labels=categories, autopct='%1.1f%%', startangle=90)
plt.title('十月支出饼图（普通）')
plt.show()

# 方式2：爆炸式饼图
plt.figure(figsize=(6, 6))
explode = (0.1, 0, 0, 0, 0, 0)  # 突出显示第一项
plt.pie(amounts, labels=categories, autopct='%1.1f%%', explode=explode, 
        shadow=True, startangle=90)
plt.title('十月支出饼图（爆炸式）')
plt.show()

# 方式3：环形图
plt.figure(figsize=(6, 6))
plt.pie(amounts, labels=categories, autopct='%1.1f%%', 
        wedgeprops=dict(width=0.3), startangle=90)
plt.title('十月支出饼图（环形）')
plt.show()

# 方式4：详细标签饼图（额外提供）
plt.figure(figsize=(6, 6))
def make_autopct(values):
    def my_autopct(pct):
        total = sum(values)
        val = int(round(pct*total/100.0))
        return '{p:.1f}%\n({v:d}元)'.format(p=pct, v=val)
    return my_autopct

plt.pie(amounts, labels=categories, autopct=make_autopct(amounts), 
        startangle=90)
plt.title('十月支出饼图（详细标签）')
plt.show()

# 打印支出统计
print(f"\n十月支出统计:")
for category, amount in expenses.items():
    percentage = (amount / total_expense) * 100
    print(f"{category}: {amount}元 ({percentage:.1f}%)")
print(f"总支出: {total_expense}元")