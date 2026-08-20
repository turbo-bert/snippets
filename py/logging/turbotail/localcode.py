import queue


def line_handler(line: str, q: queue.Queue):
    print("LINE invoked!!")
    q.put(line)

def post_handler(q: queue.Queue):
    print("POST invoked!!")
    # try:
    #     x = q.get_nowait()
    # except queue.Empty:
    #     print("POST had nothing")
    #     pass
